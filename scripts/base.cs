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
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Newtonsoft.Json;
using JetBrains.Annotations;
using mortepolita;
#endregion

namespace mortepolita{
	public class MPBG : MonoBehaviour{
		
	}

	public class MPBase{
		public static void OnLoad() /*При загрузке модификации*/
		{

		}
		
        public static void Main() /*При открытии мира*/
        {
			GameObject ItemsPosition = new GameObject("Morte-Polita-Items");
			GameObject ItemsPosition_other = new GameObject("Morte-Polita-Items-Other");
			ItemsPosition_other.transform.SetParent(ItemsPosition.transform);
			ModAPI.RegisterCategory("Morte Polita","",ModAPI.LoadSprite("Category.png"));
			MP.LoadResources();
			MP.LoadItems();
			ModAPI.Register<MPBG>();
		}
		
		public static void OnUnload() /*При выгрузке модификации*/
		{
			
		}
	}
}