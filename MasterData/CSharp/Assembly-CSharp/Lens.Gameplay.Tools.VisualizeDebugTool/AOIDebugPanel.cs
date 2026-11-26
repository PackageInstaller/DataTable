using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class AOIDebugPanel : MonoBehaviour, IPanelProvider
{
	public Text txtAOI;

	public Text txtLoadBlock;

	public Text txtAnimation;

	public Text txtBehaviorTree;

	public Text txtLookNPC;

	public Text txtAutoLod;

	public Text txtBTLodRate;

	public Text txtFrame;

	public LSlider sliderFrame;

	public LSlider[] slidersDis;

	public LSlider[] slidersRate;

	public LSlider[] slidersCount;

	public Text txtCountTotal;

	public Text[] txtCountNpc;

	public Text[] txtCountEnemy;

	public Text[] txtCountItem;

	public GameObject[] btnAnims;

	public GameObject[] btnBT;

	public GameObject[] btnBiology;

	public LSlider[] slidersBioLod;

	public LSlider[] slidersBioShadowLod;

	public static AOIDebugPara AOIPara = new AOIDebugPara();

	private int[,] itemCount = new int[3, 4];

	private int[,] itemBiologyCount = new int[3, 4];

	private int[,] itemBiologyShadowCount = new int[3, 4];

	private int[] itemTotalCount = new int[3];

	private int[] itemTotalCountActive = new int[2];

	public void SetTitle(string title)
	{
	}

	public void SetText(string msg)
	{
	}

	private void Start()
	{
		SetSilderRange();
		UpdateText();
		OnSwitch(1);
	}

	private void SetSilderRange()
	{
		for (int i = 0; i < 4; i++)
		{
			slidersDis[i].minValue = 0f;
			slidersDis[i].maxValue = 500f;
		}
		for (int j = 0; j < 4; j++)
		{
			slidersRate[j].minValue = 1f;
			slidersRate[j].maxValue = 30f;
		}
		for (int k = 0; k < 4; k++)
		{
			slidersCount[k].minValue = 0f;
			slidersCount[k].maxValue = 200f;
		}
		float[] array = new float[4] { 0.125f, 0.06f, 0.03f, 0f };
		float[] array2 = new float[4] { 0.8f, 0.5f, 0.03f, 0f };
		for (int l = 0; l < 4; l++)
		{
			slidersBioLod[l].value = array[l];
			slidersBioShadowLod[l].value = array2[l];
		}
	}

	private void UpdateText()
	{
		string text = ((!AOIPara.AOIEnable) ? "开启" : "关闭");
		txtAOI.text = text + " AOI";
		string arg = ((!AOIPara.LoadBlock) ? "加载" : "卸载");
		txtLoadBlock.text = $"{arg} {AOIPara.BlockCount} 个Block";
		string text2 = ((!AOIPara.AnimationEnable) ? "开启" : "关闭");
		txtAnimation.text = text2 + " 动画";
		string text3 = ((!AOIPara.BehaviorTreeEnable) ? "开启" : "关闭");
		txtBehaviorTree.text = text3 + " 行为树";
		string text4 = ((!AOIPara.LookNPCEnable) ? "开启" : "关闭");
		txtLookNPC.text = text4 + " LookNPC";
		string text5 = (AOIPara.AutoUpdateLod ? "开" : "关");
		txtAutoLod.text = "加载量自动升降Lod（" + text5 + "） ";
		string text6 = (AOIPara.SyncBTUpdateRate ? "开" : "关");
		txtBTLodRate.text = "更新行为树Lod逻辑帧率（" + text6 + "） ";
		txtFrame.text = $"设置最大帧数（当前{Application.targetFrameRate}）";
		CountItemCount();
		ShowAnimatorPara();
	}

	private void ShowAnimatorPara()
	{
		for (int i = 0; i < 4; i++)
		{
			slidersDis[i].value = PlayableAnimator.lodDistances[i];
		}
		for (int j = 0; j < 4; j++)
		{
			slidersRate[j].value = PlayableAnimator.lodFrameFrequencyCounts[j];
		}
		txtCountTotal.text = $"NPC:{itemTotalCountActive[0]}/{itemTotalCount[0]}  Enemy:{itemTotalCountActive[1]}/{itemTotalCount[1]}  Item:{itemTotalCount[2]}";
		for (int k = 0; k < 4; k++)
		{
			txtCountNpc[k].text = $"{itemCount[0, k].ToString()} | {itemBiologyCount[0, k]} | {itemBiologyShadowCount[0, k]}";
		}
		for (int l = 0; l < 4; l++)
		{
			txtCountEnemy[l].text = $"{itemCount[1, l].ToString()} | {itemBiologyCount[1, l]} | {itemBiologyShadowCount[1, l]}";
		}
		for (int m = 0; m < 4; m++)
		{
			txtCountItem[m].text = itemCount[2, m].ToString();
		}
	}

	public void OnClose()
	{
		gameObject.SetActive(value: false);
	}

	public void OnOpenAOI()
	{
		AOIPara.AOIEnable = !AOIPara.AOIEnable;
		UpdateText();
	}

	public void OnOpenAutoLod()
	{
		AOIPara.AutoUpdateLod = !AOIPara.AutoUpdateLod;
		UpdateText();
	}

	public void OnAOIUnloadAllBlock()
	{
		UpdateText();
	}

	public void OnLoadBlock()
	{
		AOIPara.LoadBlock = !AOIPara.LoadBlock;
		UpdateText();
	}

	public void OnEnableAnimation()
	{
		AOIPara.AnimationEnable = !AOIPara.AnimationEnable;
		UpdateAnimationEnable("[Node-NPC]");
		UpdateAnimationEnable("[Node-Enemy]");
		UpdateText();
	}

	private void UpdateAnimationEnable(string strNodeName)
	{
		Transform worldNode = AzurWorld.Instance.GetWorldNode(strNodeName);
		int childCount = worldNode.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = worldNode.GetChild(i).gameObject;
			PlayableAnimator component = gameObject.GetComponent<PlayableAnimator>();
			if ((bool)component)
			{
				component.enabled = AOIPara.AnimationEnable;
			}
			PlayableAnimator componentInChildren = gameObject.GetComponentInChildren<PlayableAnimator>();
			if ((bool)componentInChildren)
			{
				componentInChildren.enabled = AOIPara.AnimationEnable;
			}
		}
	}

	public void OnEnableBehaviorTree()
	{
		AOIPara.BehaviorTreeEnable = !AOIPara.BehaviorTreeEnable;
		if (AOIPara.BehaviorTreeEnable)
		{
			LuaManager.GetLuaEnv().DoString("L_AOI_BehaviorTree = true");
		}
		else
		{
			LuaManager.GetLuaEnv().DoString("L_AOI_BehaviorTree = false");
		}
		UpdateText();
	}

	public void OnEnableLookNPC()
	{
		AOIPara.LookNPCEnable = !AOIPara.LookNPCEnable;
		if (AOIPara.LookNPCEnable)
		{
			LuaManager.GetLuaEnv().DoString("L_AOI_LookNPC = true");
		}
		else
		{
			LuaManager.GetLuaEnv().DoString("L_AOI_LookNPC = false");
		}
		UpdateText();
	}

	public void OnUseLua()
	{
		AOIPara.UseLua = !AOIPara.UseLua;
		UpdateText();
	}

	public void OnUpdateCount()
	{
		UpdateText();
	}

	public void OnShowCount()
	{
		UpdateText();
	}

	public void OnSetBlockCcount(int index)
	{
		AOIPara.BlockCount = index;
		UpdateText();
	}

	public void OnActiveItem(int index)
	{
		getRootNode(index / 10);
	}

	public void OnSwitch(int index)
	{
		GameObject[] array = btnAnims;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(index == 1);
		}
		array = btnBT;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(index == 2);
		}
		array = btnBiology;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(index == 3);
		}
	}

	public void OnSetFrameRate()
	{
		WorldSceneManager.SetFrameRate((int)sliderFrame.value);
		UpdateText();
	}

	public void OnCloseVSync()
	{
		QualitySettings.vSyncCount = 0;
	}

	private void CountItemCount()
	{
		for (int i = 0; i < 2; i++)
		{
			itemTotalCountActive[i] = 0;
		}
		UpdateItemCount(1);
		UpdateItemCount(2);
		UpdateItemCount(3);
	}

	public void UpdateItemCount(int index)
	{
		if (index != 3)
		{
			for (int i = 0; i < 4; i++)
			{
				itemCount[index - 1, i] = 0;
			}
			for (int j = 0; j < 4; j++)
			{
				itemBiologyCount[index - 1, j] = 0;
			}
			for (int k = 0; k < 4; k++)
			{
				itemBiologyShadowCount[index - 1, k] = 0;
			}
		}
		UpdateAllNode(index, (PlayableAnimator playableCom) =>
		{
			for (int l = 0; l < 4; l++)
			{
				if (playableCom.frameFrequencyCount == PlayableAnimator.lodFrameFrequencyCounts[l])
				{
					itemTotalCountActive[index - 1]++;
					itemCount[index - 1, l]++;
				}
			}
		});
		UpdateAllNode(index, (BiologyAvatar com) =>
		{
			itemBiologyCount[index - 1, (int)com.lod.theoryLodLv]++;
			itemBiologyShadowCount[index - 1, com.lod.theoryShadowLodLv]++;
		});
	}

	private string getRootNode(int index)
	{
		string result = "";
		switch (index)
		{
		case 1:
			result = "[Node-NPC]";
			break;
		case 2:
			result = "[Node-Enemy]";
			break;
		case 3:
			result = "[Node-Item]";
			break;
		}
		return result;
	}

	public void UpdateAllNode<T>(int index, Action<T> action)
	{
		string rootNode = getRootNode(index);
		int childCount = AzurWorld.Instance.GetWorldNode(rootNode).childCount;
		itemTotalCount[index - 1] = AzurWorld.Instance.GetWorldNode(rootNode).childCount;
		if (index == 3)
		{
			return;
		}
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = AzurWorld.Instance.GetWorldNode(rootNode).GetChild(i).gameObject;
			if (gameObject.activeInHierarchy)
			{
				T val = gameObject.GetComponent<T>();
				if (val == null)
				{
					val = gameObject.GetComponentInChildren<T>();
				}
				if (val != null)
				{
					action(val);
				}
				else
				{
					Debug.LogError("No " + typeof(T).Name + " ==> " + gameObject.name);
				}
			}
		}
	}

	public void OnSetLodDis()
	{
		for (int i = 0; i < 4; i++)
		{
			PlayableAnimator.lodDistances[i] = slidersDis[i].value;
		}
		UpdateText();
	}

	public void OnUpdateLod()
	{
		for (int i = 0; i < 4; i++)
		{
			PlayableAnimator.lodFrameFrequencyCounts[i] = (int)slidersRate[i].value;
		}
		UpdateText();
	}

	public void OnUpdateBTLod()
	{
		AOIPara.SyncBTUpdateRate = !AOIPara.SyncBTUpdateRate;
		UpdateText();
	}

	public void OnUpdateBiologyLod(bool isShadow)
	{
		List<float> list = new List<float>();
		if (!isShadow)
		{
			LSlider[] array = slidersBioLod;
			foreach (LSlider lSlider in array)
			{
				list.Add(lSlider.value);
			}
		}
		else
		{
			LSlider[] array = slidersBioShadowLod;
			foreach (LSlider lSlider2 in array)
			{
				list.Add(lSlider2.value);
			}
		}
		UpdateBiology(1, isShadow, list);
		UpdateBiology(1, isShadow, list);
		UpdateBiology(2, isShadow, list);
		UpdateBiology(2, isShadow, list);
		UpdateText();
	}

	private void UpdateBiology(int index, bool isShadow, List<float> lodSections)
	{
		UpdateAllNode(index, (BiologyAvatar obj) =>
		{
			if (!isShadow)
			{
				obj.lod.lodSections = lodSections;
			}
			else
			{
				obj.lod.shadowLodSections = lodSections;
			}
		});
	}
}
