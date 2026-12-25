using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleResultNameGroupUICtrl : UIControllerBase
{
	private readonly List<BotGameBattleResultNameItemUICtrl> m_itemCtrls = new List<BotGameBattleResultNameItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameRoot;

	public static BotGameBattleResultNameGroupUICtrl CreatePrefab(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuNameGroupPrefab.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<BotGameBattleResultNameGroupUICtrl>(gameObject);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrls.Clear();
		foreach (GameObject child in m_nameRoot.GetChildren())
		{
			m_itemCtrls.Add(GameObjectUtility.AddControllerToGameObject<BotGameBattleResultNameItemUICtrl>(child));
		}
	}

	public void UpdateView(BotGameBattleResultContext p1)
	{
		List<CharSimplestInfo> sceneFormationInfos = p1.GetSceneFormationInfos();
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			CharSimplestInfo charSimplestInfo = ((i < sceneFormationInfos.Count) ? sceneFormationInfos.get_Item(i) : null);
			BotGameBattleResultRow sceneRow = p1.GetSceneRow(i);
			string p2 = null;
			if (sceneRow != null)
			{
				if (sceneRow.DamageRank == 0)
				{
					p2 = StringTableId.StringTableId_PeakArenaStatistic_AttackDamageMax.GetString();
				}
				else if (sceneRow.DamageRank == 1)
				{
					p2 = StringTableId.StringTableId_BotGameStatistic_DamageSec.GetString();
				}
				else if (sceneRow.DamageRank == 2)
				{
					p2 = StringTableId.StringTableId_BotGameStatistic_DamageThird.GetString();
				}
			}
			else if (charSimplestInfo != null)
			{
				p2 = StringTableId.StringTableId_BotGameStatistic_UnFormat.GetString();
			}
			m_itemCtrls.get_Item(i).UpdateView(charSimplestInfo, p2);
			m_itemCtrls.get_Item(i).SetVisible(p1: false);
		}
	}

	public void ShowItem(int p1)
	{
		if (p1 >= 0 && p1 < m_itemCtrls.Count)
		{
			m_itemCtrls.get_Item(p1).SetVisible(p1: true);
		}
	}

	public void ShowAll()
	{
		foreach (BotGameBattleResultNameItemUICtrl itemCtrl in m_itemCtrls)
		{
			itemCtrl.SetVisible(p1: true);
		}
	}

	public void HideAll()
	{
		foreach (BotGameBattleResultNameItemUICtrl itemCtrl in m_itemCtrls)
		{
			itemCtrl.SetVisible(p1: false);
		}
	}
}
