/*
[*==========================================================================================================*]
[|                                           Morte Polita                                                   |]
[|                                 By Woowz11  License: BY-NC-ND 4.0                                        |]
[*==========================================================================================================*]
*/

#region Using
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Newtonsoft.Json;
using JetBrains.Annotations;
using mortepolita;
#endregion

namespace mortepolita{
	public static class MP{
		public static string ModID = "?";
		public static string GameID = "1118200";

		#region Paths
		public static string PathData{ /*Получить позицию папки "People Playground_Data"*/
			get{ return Application.dataPath; }
		}
		
		public static string PathDataGame{ /*Получить позицию папки с игрой*/
			get{ return PathData.Combine(".."); }
		}
		
		public static string PathDataSteam{ /*Получить позицию Steam*/
			get{ return PathDataGame.Combine("../.."); }
		}
		
		public static string PathDataSteamMods{ /*Получить позицию модов мастерской Steam*/
			get{ return PathDataSteam.Combine("workshop/content/"+GameID); }
		}
		
		public static string PathDataMods{ /*Получить позицию папки "Mods"*/
			get{ return PathDataGame.Combine("Mods"); }
		}
		
		/*Соеденить пути*/
		public static string Combine(this string path, string path_tag){
			return Path.GetFullPath(Path.Combine(path,path_tag));
		}
		#endregion

		public static Dictionary<string,Sprite> Sprites = new Dictionary<string,Sprite>();

		public static Sprite LoadSprite(string path){
			Sprite result = Sprites[path];
			return result;
		}

		public static void LoadResources(){
			string path = PathDataMods.Combine("Morte-Polita");
			if (!Directory.Exists(path)){
				path = PathDataSteamMods.Combine(ModID);
			}
			
			path = path.Combine("resources");
			foreach (var file in Directory.GetFiles(path, "*.*", SearchOption.AllDirectories)){
   				if(Path.GetExtension(file).ToLower() == ".png"){
					float Size = 1f;
					if(file.Contains("_col")){
						Debug.Log("HAS COLLISION");
						Size = 10f;
					}
					Sprites.Add(file.Replace(path+"\\","").Replace(Path.GetExtension(file),""),ModAPI.LoadSprite(file,Size));
				}
			}
		}

		public enum ItemType{
			Item,
			Monster,
			Spell,
			Mechanism,
			ClayTablet,
			Ingredient
		}

		public static GameObject GetGObject(string setname = null, string name = ""){
			GameObject result = null;
			if(name == ""){
				result = ModAPI.CreatePhysicalObject("New Item",LoadSprite("Test"));
			}else{
				result =  GameObject.Instantiate(ModAPI.FindSpawnable(name).Prefab);
			}
			result.SetActive(false);
			result.transform.SetParent(GameObject.Find("Morte-Polita-Items").transform);
			result.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = true;
			if(setname != null){result.name = setname;}
			return result;
		}

		public static int NameID = 0;
		public static void AddItem(string name = null, string desc = null, string icon = null, ItemType typ = ItemType.Item, GameObject obj = null){
			if(name == null){name = "New Item ("+NameID.ToString()+")"; NameID+=1;}
			if(desc == null){desc = "";}
			if(icon == null){icon = "Test";}
			if(obj == null){obj = GetGObject();}
			SpawnableAsset SA = new SpawnableAsset();
			SA.Prefab = obj;
			ModAPI.Register(new Modification(){
				OriginalItem = SA,
        		NameOverride = name,
        		DescriptionOverride = desc,
				NameToOrderByOverride = typ.ToString()+"-"+name,
        		CategoryOverride = ModAPI.FindCategory("Morte Polita"),
        		ThumbnailOverride = LoadSprite(icon),
        		AfterSpawn = (go) => {
					go.transform.SetParent(null); 
					go.SetActive(true);
					if(go.HasComponent<RandomSpriteBehaviour>()){
						go.GetComponent<RandomSpriteBehaviour>().PickRandomOnStart = false;
					}
				}
			});
		}

		/*########################################################################################################################*/

		public static void ChangeMaterial(this GameObject go, PhysicalProperties material){/*Изменить физические свойства*/
			go.GetComponent<PhysicalBehaviour>().Properties = material;
		}
		public static void ChangeMaterial(this GameObject go, string material){/*Изменить физические свойства*/
			go.ChangeMaterial(ModAPI.FindPhysicalProperties(material));
		}
		public static void ChangeSprite(this GameObject go, Sprite sprite){/*Изменить спрайт*/
			go.GetComponent<SpriteRenderer>().sprite = sprite;
		}
		public static void ChangeSprite(this GameObject go, string sprite){/*Изменить спрайт*/
			go.ChangeSprite(LoadSprite(sprite));
		}
		public static void RemoveCollision(this GameObject go){/*Удаление коллизий*/
			 foreach (var col in go.GetComponents<Collider2D>())
             {
                UnityEngine.Object.Destroy(col);
             }
		}
		public static void UpdateCollision(this GameObject go, Sprite sprite = null){/*Создание коллизии*/
			go.RemoveCollision();
			Sprite oldsprite = go.GetComponent<SpriteRenderer>().sprite;
			if(sprite!=null){
				go.ChangeSprite(sprite);
			}
			go.FixColliders();
			go.ChangeSprite(oldsprite);
		}
		public static void UpdateCollision(this GameObject go, string sprite){/*Создание коллизии*/
			go.UpdateCollision(LoadSprite(sprite));
		}
		public static bool HasComponent<T>(this GameObject go) where T : Component{/*Проверить на наличие компонента*/
			bool result = false;
			if(go.GetComponent<T>()!=null){result = true;}
			return result;
		}
		public static void AddOrNotComponent<T>(this GameObject go) where T : Component{/*Добавить компонент, или если он уже есть то нет*/
			if(!go.HasComponent<T>()){
				go.AddComponent<T>();
			}
		}
		public static void AddHoldingPosition(this GameObject go, Vector2 pos){/*Добавление точек хвата*/
			go.GetComponent<PhysicalBehaviour>().HoldingPositions = go.GetComponent<PhysicalBehaviour>().HoldingPositions.Add<Vector3>(new Vector3(pos.x,pos.y));
		}
		public static void RemoveHoldingPosition(this GameObject go){/*Удаление всех точек хвата*/
			go.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
		}
		public static T[] Add<T>(this T[] array, T t){/*Добавить элемент в масив*/
			T[] newarray = new T[array.Length+1];
			for(int i = 0; i<array.Length; i++){
				newarray[i] = array[i];
			}
			newarray[array.Length] = t;
			array = newarray;
			return newarray;
		}
		public static GameObject Clone(this GameObject go, string name = ""){/*Клонировать объект*/
			GameObject result = GameObject.Instantiate(go);
			if(name != ""){result.name = name;}
			return result;
		}
		public static void SetMass(this GameObject go, float mass){/*Изменить массу*/
			go.GetComponent<Rigidbody2D>().mass = mass;
		}
		public static void AddRandomTexture(this GameObject go, Sprite sprite){/*Добавить случайную текстуру*/
			bool First = !go.HasComponent<RandomSpriteBehaviour>();
			RandomSpriteBehaviour rsb = go.GetOrAddComponent<RandomSpriteBehaviour>();
			if(First){
				rsb.sprites = rsb.sprites.Add<Sprite>(go.GetComponent<SpriteRenderer>().sprite);
			}
			rsb.sprites = rsb.sprites.Add<Sprite>(sprite);
		}
		public static void AddRandomTexture(this GameObject go, string sprite){/*Добавить случайную текстуру*/
			go.AddRandomTexture(LoadSprite(sprite));
		}

		/*########################################################################################################################*/

		public static void LoadItems(){ /*Загрузка предметов*/
			GameObject ClayTablet = GetGObject("Clay Tablet");
			ClayTablet.ChangeMaterial("Rock");
			ClayTablet.ChangeSprite("ClayTablet");
			ClayTablet.AddRandomTexture("ClayTablet1");
			ClayTablet.AddRandomTexture("ClayTablet2");
			ClayTablet.AddRandomTexture("ClayTablet3");
			ClayTablet.UpdateCollision("ClayTablet_col");
			ClayTablet.AddHoldingPosition(Vector2.zero);
			ClayTablet.AddHoldingPosition(new Vector2(-0.1f,0));
			ClayTablet.AddHoldingPosition(new Vector2(0.1f,0));
			ClayTablet.AddHoldingPosition(new Vector2(0,-0.1f));
			ClayTablet.AddHoldingPosition(new Vector2(0,0.1f));
			AddItem("Empty Clay Tablet","",null,ItemType.ClayTablet,ClayTablet);

			GameObject Flower = GetGObject("Dandelion");
			Flower.ChangeMaterial("Soft");
			Flower.ChangeSprite("Dandelion");
			Flower.UpdateCollision("Dandelion_col");
			Flower.AddHoldingPosition(Vector2.zero);
			Flower.SetMass(0.1f);
			AddItem("Dandelion","",null,ItemType.Ingredient,Flower);

			GameObject Lupinus = Flower.Clone("Lupinus");
			Lupinus.ChangeSprite("Lupinus");
			Lupinus.UpdateCollision("Lupinus_col");
			Lupinus.RemoveHoldingPosition();
			Lupinus.AddHoldingPosition(new Vector2(0,-0.4f));
			AddItem("Lupinus","",null,ItemType.Ingredient,Lupinus);

			GameObject FlowerPassifloraEdulis = Flower.Clone("Flower Passiflora Edulis");
			FlowerPassifloraEdulis.ChangeSprite("FlowerPassifloraEdulis");
			FlowerPassifloraEdulis.UpdateCollision("FlowerPassifloraEdulis_col");
			AddItem("Flower Passiflora Edulis","",null,ItemType.Ingredient,FlowerPassifloraEdulis);

			GameObject Mushroom = GetGObject("Amanita");
			Mushroom.ChangeMaterial("Soft");
			Mushroom.ChangeSprite("Amanita");
			Mushroom.UpdateCollision("Amanita_col");
			Mushroom.AddHoldingPosition(new Vector2(0,-0.1f));
			Mushroom.SetMass(0.1f);
			AddItem("Amanita","",null,ItemType.Ingredient,Mushroom);

			GameObject HydnellumPeckii = Mushroom.Clone("Hydnellum Peckii");
			HydnellumPeckii.ChangeSprite("HydnellumPeckii");
			HydnellumPeckii.UpdateCollision("HydnellumPeckii_col");
			HydnellumPeckii.RemoveHoldingPosition();
			HydnellumPeckii.AddHoldingPosition(Vector2.zero);
			AddItem("Hydnellum Peckii","",null,ItemType.Ingredient,HydnellumPeckii);
		}

	}
}