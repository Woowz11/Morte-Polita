/*
[*==========================================================================================================*]
[|								              Morte Polita          										|]
[|								   By Woowz11	License: BY-NC-ND 4.0										|]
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
					Sprites.Add(file.Replace(path+"\\","").Replace(Path.GetExtension(file),""),ModAPI.LoadSprite(file));
				}
			}
		}

		public enum ItemType{
			Item,
			Monster
		}

		public static GameObject GetGObject(string name = ""){
			GameObject result = null;
			if(name == ""){
				result = ModAPI.CreatePhysicalObject("New Item",LoadSprite("Test"));
			}else{
				result =  GameObject.Instantiate(ModAPI.FindSpawnable(name).Prefab);
			}
			result.SetActive(false);
			result.transform.SetParent(GameObject.Find("Morte-Polita-Items").transform);
			return result;
		}

		public static int NameID = 0;
		public static void AddItem(GameObject obj = null, string name = null, string desc = null, string icon = null, ItemType typ = ItemType.Item){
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
        		CategoryOverride = ModAPI.FindCategory("Misc."),
        		ThumbnailOverride = LoadSprite(icon),
        		AfterSpawn = (Instance) => {Instance.transform.SetParent(null); Instance.SetActive(true);}
			});
		}

		public static void LoadItems(){
			AddItem();
			AddItem(GetGObject("Brick"));
		}

	}
}