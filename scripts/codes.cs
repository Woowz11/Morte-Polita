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
		public static Dictionary<string,GameObject> SavedObjects = new Dictionary<string,GameObject>();

		public static void LoadResources(){
			SavedObjects = new Dictionary<string,GameObject>();
			
			SavedObjects.Add("FlaskBase",GetGObject(null,"Flask",true));
			SavedObjects.Add("Metal",GetGObject(null,"Rod",true));
			SavedObjects.Add("Wood",GetGObject(null,"Stick",true));
			SavedObjects.Add("Default",GetGObject(null,"Brick",true));

			if(Sprites.Count!=0){return;}
			string path = PathDataMods.Combine("Morte-Polita");
			if (!Directory.Exists(path)){
				path = PathDataSteamMods.Combine(ModID);
			}
			
			path = path.Combine("resources");
			foreach (var file in Directory.GetFiles(path, "*.*", SearchOption.AllDirectories)){
   				if(Path.GetExtension(file).ToLower() == ".png"){
					float Size = 1f;
					if(file.Contains("_col")){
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

		public enum Aspects{
			J_Empty,
			T_Toxins,
			H_Hallucinogens,
			L_Luck,
			K_Cursed,
			R_Restorative,
			P_Fortitude,
			S_Speed,
			I_Intelligence,
			O_Mystery,
			F_Heat,
			C_Coldness,
			E_Electronicity,
			M_Magnetism,
			X_Magic,
			Z_Dexterity,
			Y_Strength,
			U_Affordability
		}

		public static GameObject GetGObject(string setname = null, string name = "", bool toother = false){
			GameObject result = null;
			if(name == ""){
				result = ModAPI.CreatePhysicalObject("New Item",LoadSprite("Test"));
			}else{
				result = GameObject.Instantiate(ModAPI.FindSpawnable(name).Prefab);
			}
			result.SetActive(false);
			string parent = "Morte-Polita-Items";
			if(toother){parent = "Morte-Polita-Items-Other";}
			result.SetParent(GameObject.Find(parent));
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
			SpawnableAsset SA = ScriptableObject.CreateInstance<SpawnableAsset>();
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

		public static Sprite LoadSprite(string path){/*Получить спрайт из хранилища*/
			Sprite result = Sprites[path];
			return result;
		}
		public static Texture2D LoadTexture(string path){/*Получить текстуру из хранилища*/
			return LoadSprite(path).texture;
		}
		public static void ChangeMaterial(this GameObject go, PhysicalProperties material, bool witheffects = true){/*Изменить физические свойства*/
			if(witheffects){
				string name = material.name.Replace("(Clone)","");
				if(name == "Metal" || name == "Hollow metal" || name == "Flammable metal" || name == "AndroidArmour" || name == "Weapon"){
					if(go.HasComponent<BurnableSpriteBehaviour>()){GameObject.Destroy(go.GetComponent<BurnableSpriteBehaviour>());}
					go.GetComponent<SpriteRenderer>().sharedMaterial = SavedObjects["Metal"].GetComponent<SpriteRenderer>().sharedMaterial;
					go.GetOrAddComponent<GlowingHotMetalBehaviour>();
				}else if(name == "Wood" || name == "Plastic" || name == "Bowling pin" || name == "Soft"){
					if(go.HasComponent<GlowingHotMetalBehaviour>()){GameObject.Destroy(go.GetComponent<GlowingHotMetalBehaviour>());}
					go.GetComponent<SpriteRenderer>().sharedMaterial = SavedObjects["Wood"].GetComponent<SpriteRenderer>().sharedMaterial;
					go.GetOrAddComponent<BurnableSpriteBehaviour>();
				}else{
					if(go.HasComponent<BurnableSpriteBehaviour>()){GameObject.Destroy(go.GetComponent<BurnableSpriteBehaviour>());}
					if(go.HasComponent<GlowingHotMetalBehaviour>()){GameObject.Destroy(go.GetComponent<GlowingHotMetalBehaviour>());}
					go.GetComponent<SpriteRenderer>().sharedMaterial = SavedObjects["Default"].GetComponent<SpriteRenderer>().sharedMaterial;
				}
			}
			go.GetComponent<PhysicalBehaviour>().Properties = material;
		}
		public static void ChangeMaterial(this GameObject go, string material, bool witheffects = true){/*Изменить физические свойства*/
			go.ChangeMaterial(ModAPI.FindPhysicalProperties(material));
		}
		public static void ChangeSprite(this GameObject go, Sprite sprite, bool removeother = true){/*Изменить спрайт*/
			if(removeother){go.RemoveRandomTexture();}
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
				go.ChangeSprite(sprite,false);
			}
			go.FixColliders();
			go.ChangeSprite(oldsprite,false);
		}
		public static void UpdateCollision(this GameObject go, string sprite){/*Создание коллизии*/
			go.UpdateCollision(LoadSprite(sprite));
		}
		public static bool HasComponent<T>(this GameObject go) where T : Component{/*Проверить на наличие компонента*/
			if(go.GetComponent<T>()!=null){return true;}
			return false;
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
			result.SetParent(GameObject.Find("Morte-Polita-Items"));
			if(name != ""){result.name = name;}
			return result;
		}
		public static void SetMass(this GameObject go, float mass){/*Изменить массу*/
			go.GetComponent<Rigidbody2D>().mass = mass;
		}
		public static void RemoveRandomTexture(this GameObject go){/*Удалить случайные текстуры*/
			Debug.Log("remove random "+go.name);
			if(go.HasComponent<RandomSpriteBehaviour>()){
				Debug.Log("has random remove random "+go.name);
				GameObject.Destroy(go.GetComponent<RandomSpriteBehaviour>());
			}
		}
		public static void AddRandomTexture(this GameObject go, Sprite sprite){/*Добавить случайную текстуру*/
			Debug.Log("add random "+go.name);
			bool First = !go.HasComponent<RandomSpriteBehaviour>();
			RandomSpriteBehaviour rsb = go.GetOrAddComponent<RandomSpriteBehaviour>();
			if(First){
				Debug.Log("don't has random add random "+go.name);
				rsb.sprites = rsb.sprites.Add<Sprite>(go.GetComponent<SpriteRenderer>().sprite);
			}
			rsb.sprites = rsb.sprites.Add<Sprite>(sprite);
		}
		public static void AddRandomTexture(this GameObject go, string sprite){/*Добавить случайную текстуру*/
			go.AddRandomTexture(LoadSprite(sprite));
		}
		public static void AddDestructionInPieces(this GameObject go){/*Добавить разрушение на кусочки*/
			go.GetOrAddComponent<DestructionPieces>();
		}
		public static int MathRandom(int min, int max){/*Возращает случайное число от min до max включительно*/
			return (int)Math.Floor(UnityEngine.Random.Range((float)min,(float)max));
		}
		public static float MathRandom(){/*Возращает случайное дробное число от 0 до 1*/
			return UnityEngine.Random.Range(0,1);
		}
		public static void MakeRemovable(this GameObject go){/*Делает объект удаляемым после очистки карты*/
			go.layer = LayerMask.NameToLayer("Objects");
		}
		public static void CreatePhysicalParticle(Texture2D texture, Vector2 pos, bool hascollision, float power, float size, Color color){/*Создать эффект с физикой*/
			GameObject particle = new GameObject("MP_Particle");
			particle.MakeRemovable();
			ParticleSystem ps = particle.AddComponent<ParticleSystem>();
			ps.emissionRate = 0;
			ps.gravityModifier = 1;
			ps.loop = false;
			ps.playOnAwake = false;
			ps.simulationSpace = ParticleSystemSimulationSpace.World;
			particle.transform.position = pos;
			ps.startLifetime = 3;
			ps.startSize = (texture.width/38.888f)*size;
			ps.startSpeed = power;
			ps.time = 0.05f;
			ps.startColor = color;
			var ps_col = ps.collision;
			ps_col.bounceMultiplier = 0.6f;
			ps_col.collidesWith = 2048;
			ps_col.dampenMultiplier = 0.5f;
			ps_col.enabled = hascollision;
			ps_col.maxCollisionShapes = 16;
			ps_col.mode = ParticleSystemCollisionMode.Collision2D;
			ps_col.quality = ParticleSystemCollisionQuality.Medium;
			ps_col.radiusScale = 0.3f;
			ps_col.type = ParticleSystemCollisionType.World;
			var ps_em = ps.emission;
			ps_em.burstCount = 1;
			ps_em.rateMultiplier = 0;
			ps_em.rateOverTimeMultiplier = 0;
			var ps_sh = ps.shape;
			ps_sh.box = new Vector3(0.07f,1,1);
			ps_sh.meshScale = 0.07f;
			ps_sh.rotation = new Vector3(0,0,MathRandom(0,360));
			ps_sh.scale = new Vector3(0.07f,1,1);
			ps_sh.shapeType = ParticleSystemShapeType.SingleSidedEdge;
			ps.startRotation = MathRad(MathRandom(0,360));
			ps.maxParticles = 1;
			ParticleSystemRenderer psr = particle.GetComponent<ParticleSystemRenderer>();
			Material mat = ModAPI.FindMaterial("Sprites-Default");
			mat.mainTexture = texture;
			psr.material = mat;

			ps.Play();
			GameObject.Destroy(particle,10);
		}
		public static void CreatePhysicalParticle(string texture, Vector2 pos, bool hascollision, float power, float size, Color color){/*Создать эффект с физикой*/
			CreatePhysicalParticle(LoadTexture(texture),pos,hascollision,power,size,color);
		}
		public static void CreatePhysicalParticle(string texture, Vector2 pos, bool hascollision = false, float power = 0, float size = 1){/*Создать эффект с физикой*/
			CreatePhysicalParticle(LoadTexture(texture),pos,hascollision,power,size,Color.white);
		}
		public static float MathRad(int deg){/*Превращает градусы в радианы*/
			return (float)((Math.PI/180)*deg);
		}
		public static T GetRandom<T>(this List<T> list){/*Получить случайный элемент из списка*/
			return list[MP.MathRandom(0,list.Count-1)];
		}
		public static void AddAspects(this GameObject go, List<Aspects> aspects){/*Добавляет аспекты предмету*/
			Ingredient ing = go.GetOrAddComponent<Ingredient>();
			ing.Aspects = aspects;
		}
		public static void SetLayer(this GameObject go, string name = "", int order = 1){/*Изменить слой объекта*/
			if(name!=""){go.GetComponent<SpriteRenderer>().sortingLayerName = name;}
			go.GetComponent<SpriteRenderer>().sortingOrder = order;
		}
		public static T CopyComponent<T>(this T original, GameObject destination) where T : Component/*Клонировать компонент в другой объект*/
		{
			System.Type type = original.GetType();
			Component copy = destination.AddComponent(type);
			System.Reflection.FieldInfo[] fields = type.GetFields();
			foreach (System.Reflection.FieldInfo field in fields)
			{
				field.SetValue(copy, field.GetValue(original));
			}
			return copy as T;
		}
		public static GameObject GetChild(this GameObject go, string name){/*Получить чилдрен объект из объекта по имени*/
			GameObject result = go.transform.Find(name).gameObject;
			if(result==null){Debug.LogError("Не найден чилдрен объект ["+name+"] в объекте ["+go.name+"]!");}
			return result;
		}
		public static void SetParent(this GameObject go, GameObject parent){/*Установить родителя*/
			go.transform.SetParent(parent.transform);
		}
		public static void AddMask(this GameObject go, Sprite mask){/*Добавить маску*/
			GameObject maskobj = new GameObject(go.name+"_mask");
			maskobj.transform.SetParent(go.transform);
			maskobj.transform.position = go.transform.position;
			maskobj.MakeRemovable();
			SpriteMask maskcom = maskobj.AddComponent<SpriteMask>();
			maskcom.sprite = mask;
			go.GetComponent<SpriteRenderer>().maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
		}
		public static void MakeItFlask(this GameObject go, Vector2 liquidsize, Sprite mask, bool BottomLiquid = false){/*Добавляет хранилище для жидкости*/
			if(!go.HasComponent<FlaskBehaviour>()){
				GameObject flaskbase = SavedObjects["FlaskBase"];
				GameObject liquid = GameObject.Instantiate(flaskbase.GetChild("liquid"));
				liquid.SetParent(go);
				FlaskBehaviour fb = flaskbase.GetComponent<FlaskBehaviour>().CopyComponent<FlaskBehaviour>(go);
				LiquidContainerController lcc = liquid.GetComponent<LiquidContainerController>();
				fb.LiquidContainer = lcc;
				if(BottomLiquid){liquid.SetLayer("",-1);}
				liquid.transform.localScale = new Vector3(liquidsize.x,liquidsize.y,0);
				liquid.AddMask(mask);
			}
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

			GameObject Potion = GetGObject("Potion Jar");
			Potion.AddDestructionInPieces();
			Potion.ChangeMaterial("Glass");
			Potion.ChangeSprite("PotionJar");
			Potion.UpdateCollision("PotionJar_col");
			Potion.AddHoldingPosition(new Vector2(0,0.05f));
			Potion.SetMass(0.1f);
			Potion.MakeItFlask(new Vector2(0.2f,0.429f),LoadSprite("PotionJar_mask"),true);
			AddItem("Potion Jar","",null,ItemType.Item,Potion);

			GameObject Aspectovator = GetGObject("Aspectovator");
			Aspectovator.ChangeMaterial("Metal");
			Aspectovator.ChangeSprite("Aspectovator");
			Aspectovator.UpdateCollision("Aspectovator_col");
			Aspectovator.AddHoldingPosition(new Vector2(-0.35f,0));
			Aspectovator.SetMass(0.3f);
			AddItem("Aspectovator","",null,ItemType.Item,Aspectovator);

			GameObject Cauldron = GetGObject("Cauldron");
			Cauldron.ChangeMaterial("Metal");
			Cauldron.ChangeSprite("Cauldron");
			Cauldron.UpdateCollision("Cauldron_col");
			Cauldron.SetMass(10f);
			Cauldron.SetLayer("Foreground",100);
			AddItem("Cauldron","",null,ItemType.Item,Cauldron);

			GameObject Bark = GetGObject("Acacia Bark");
			Bark.ChangeMaterial("Wood");
			Bark.ChangeSprite("AcaciaBark");
			Bark.UpdateCollision("AcaciaBark_col");
			Bark.AddHoldingPosition(Vector2.zero);
			Bark.SetMass(0.3f);
			Bark.AddAspects(new List<Aspects>{Aspects.P_Fortitude,Aspects.I_Intelligence,Aspects.F_Heat});
			AddItem("Acacia Bark","",null,ItemType.Ingredient,Bark);

			GameObject Flower = GetGObject("Dandelion");
			Flower.AddDestructionInPieces();
			Flower.ChangeMaterial("Soft");
			Flower.ChangeSprite("Dandelion");
			Flower.AddRandomTexture("Dandelion1");
			Flower.AddRandomTexture("Dandelion2");
			Flower.UpdateCollision("Dandelion_col");
			Flower.AddHoldingPosition(Vector2.zero);
			Flower.SetMass(0.1f);
			Flower.AddAspects(new List<Aspects>{Aspects.Y_Strength,Aspects.S_Speed,Aspects.K_Cursed});
			AddItem("Dandelion","",null,ItemType.Ingredient,Flower);

			GameObject Lupinus = Flower.Clone("Lupinus");
			Debug.Log(Lupinus.HasComponent<RandomSpriteBehaviour>());
			Lupinus.ChangeSprite("Lupinus");
			Debug.Log(Lupinus.HasComponent<RandomSpriteBehaviour>());
			Lupinus.AddRandomTexture("Lupinus1");
			Debug.Log(Lupinus.HasComponent<RandomSpriteBehaviour>());
			Lupinus.UpdateCollision("Lupinus_col");
			Debug.Log(Lupinus.HasComponent<RandomSpriteBehaviour>());
			Lupinus.RemoveHoldingPosition();
			Lupinus.AddHoldingPosition(new Vector2(0,-0.4f));
			Lupinus.AddAspects(new List<Aspects>{Aspects.M_Magnetism,Aspects.X_Magic});
			AddItem("Lupinus","",null,ItemType.Ingredient,Lupinus);

			GameObject FlowerPassifloraEdulis = Flower.Clone("Flower Passiflora Edulis");
			FlowerPassifloraEdulis.ChangeSprite("FlowerPassifloraEdulis");
			FlowerPassifloraEdulis.AddRandomTexture("FlowerPassifloraEdulis1");
			FlowerPassifloraEdulis.UpdateCollision("FlowerPassifloraEdulis_col");
			FlowerPassifloraEdulis.AddAspects(new List<Aspects>{Aspects.C_Coldness,Aspects.S_Speed,Aspects.P_Fortitude,Aspects.Z_Dexterity});
			AddItem("Flower Passiflora Edulis","",null,ItemType.Ingredient,FlowerPassifloraEdulis);

			GameObject Trifolium = Flower.Clone("Trifolium");
			Trifolium.ChangeSprite("Trifolium");
			Trifolium.UpdateCollision("Trifolium_col");
			Trifolium.AddAspects(new List<Aspects>{Aspects.L_Luck});
			AddItem("Trifolium","",null,ItemType.Ingredient,Trifolium);

			GameObject EleutherococcusSenticosus = Flower.Clone("Eleutherococcus Senticosus");
			EleutherococcusSenticosus.ChangeSprite("EleutherococcusSenticosus");
			EleutherococcusSenticosus.UpdateCollision("EleutherococcusSenticosus_col");
			EleutherococcusSenticosus.AddAspects(new List<Aspects>{Aspects.Y_Strength,Aspects.O_Mystery});
			AddItem("Eleutherococcus Senticosus","",null,ItemType.Ingredient,EleutherococcusSenticosus);

			GameObject TribulusTerrestris = Flower.Clone("Tribulus Terrestris");
			TribulusTerrestris.ChangeSprite("TribulusTerrestris");
			TribulusTerrestris.UpdateCollision("TribulusTerrestris_col");
			TribulusTerrestris.AddAspects(new List<Aspects>{Aspects.Y_Strength,Aspects.P_Fortitude,Aspects.P_Fortitude});
			AddItem("Tribulus Terrestris","",null,ItemType.Ingredient,TribulusTerrestris);

			GameObject PanaxRoot = Flower.Clone("Panax Root");
			PanaxRoot.ChangeSprite("PanaxRoot");
			PanaxRoot.UpdateCollision("PanaxRoot_col");
			PanaxRoot.AddAspects(new List<Aspects>{Aspects.I_Intelligence});
			AddItem("Panax Root","",null,ItemType.Ingredient,PanaxRoot);

			GameObject Mushroom = GetGObject("Amanita");
			Mushroom.AddDestructionInPieces();
			Mushroom.ChangeMaterial("Soft");
			Mushroom.ChangeSprite("Amanita");
			Mushroom.AddRandomTexture("Amanita1");
			Mushroom.UpdateCollision("Amanita_col");
			Mushroom.AddHoldingPosition(new Vector2(0,-0.1f));
			Mushroom.SetMass(0.1f);
			Mushroom.AddAspects(new List<Aspects>{Aspects.T_Toxins,Aspects.H_Hallucinogens});
			AddItem("Amanita","",null,ItemType.Ingredient,Mushroom);

			GameObject HydnellumPeckii = Mushroom.Clone("Hydnellum Peckii");
			HydnellumPeckii.ChangeSprite("HydnellumPeckii");
			HydnellumPeckii.AddRandomTexture("HydnellumPeckii1");
			HydnellumPeckii.UpdateCollision("HydnellumPeckii_col");
			HydnellumPeckii.RemoveHoldingPosition();
			HydnellumPeckii.AddHoldingPosition(Vector2.zero);
			HydnellumPeckii.AddAspects(new List<Aspects>{Aspects.T_Toxins,Aspects.T_Toxins,Aspects.K_Cursed});
			AddItem("Hydnellum Peckii","",null,ItemType.Ingredient,HydnellumPeckii);

			GameObject GanodermaLucidum = Mushroom.Clone("Ganoderma Lucidum");
			GanodermaLucidum.ChangeSprite("GanodermaLucidum");
			GanodermaLucidum.UpdateCollision("GanodermaLucidum_col");
			GanodermaLucidum.RemoveHoldingPosition();
			GanodermaLucidum.AddHoldingPosition(Vector2.zero);
			GanodermaLucidum.AddAspects(new List<Aspects>{Aspects.F_Heat,Aspects.F_Heat,Aspects.R_Restorative});
			AddItem("Ganoderma Lucidum","",null,ItemType.Ingredient,GanodermaLucidum);

			GameObject Cordyceps = Mushroom.Clone("Cordyceps");
			Cordyceps.ChangeSprite("Cordyceps");
			Cordyceps.UpdateCollision("Cordyceps_col");
			Cordyceps.RemoveHoldingPosition();
			Cordyceps.AddHoldingPosition(Vector2.zero);
			Cordyceps.AddAspects(new List<Aspects>{Aspects.I_Intelligence,Aspects.T_Toxins,Aspects.H_Hallucinogens,Aspects.Z_Dexterity});
			AddItem("Cordyceps","",null,ItemType.Ingredient,Cordyceps);
		}

	}

	public class Ingredient : MonoBehaviour{/*Скрипт ингридиента*/
		public List<MP.Aspects> Aspects = new List<MP.Aspects>();
	}
	
	public class DestructionPieces : MonoBehaviour{/*Скрипт на разрушение объекта при выстрелах и сожжении*/
		PhysicalBehaviour pb;
		public void Start(){
			pb = base.gameObject.GetComponent<PhysicalBehaviour>();
		}
		public void Destruction(){
			Texture2D texture = base.gameObject.GetComponent<SpriteRenderer>().sprite.texture;
			List<Color> colors = new List<Color>();
			foreach(Color pixel in texture.GetPixels(0)){
				if(pixel.a>0){colors.Add(pixel);}
			}
			int rand = MP.MathRandom(15,30);
			for(int i = 0; i<rand; i++){
				MP.CreatePhysicalParticle("Pixel",base.transform.position,true,3*base.transform.localScale.y,base.transform.localScale.y,colors.GetRandom<Color>());
			}
			GameObject.Destroy(base.gameObject);
		}
		public void Shot(Shot shot){
			Destruction();
		}
		public void OnFragmentHit(float force){
			Destruction();
		}
		public void FixedUpdate() {
			if(pb.BurnProgress > 0.5f){
				Destruction();
			}
		}
	}
}