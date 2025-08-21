using BepInEx;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;



[BepInPlugin("pantoufle.premier.mod", "premier mod", "0.0.0")]
[BepInProcess("Rounds.exe")]
public class main : BaseUnityPlugin{
    internal static string modInitials = "PM";
    internal static AssetBundle assets;
	void Awake(){
        assets = Jotunn.Utils.AssetUtils.LoadAssetBundleFromResources("premierassets", typeof(main).Assembly);
    }
	void Start(){
        assets.LoadAsset<GameObject>("ModCards").GetComponent<CardHolder>().RegisterCards();
    }

}