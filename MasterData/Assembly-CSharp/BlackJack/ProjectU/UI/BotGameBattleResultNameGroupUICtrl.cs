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

	public static BotGameBattleResultNameGroupUICtrl CreatePrefab(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuNameGroupPrefab.prefab"), _1, _1: false);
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

	public void UpdateView(BotGameBattleResultContext _1)
	{
		List<CharSimplestInfo> sceneFormationInfos = _1.GetSceneFormationInfos();
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			CharSimplestInfo charSimplestInfo = ((i < sceneFormationInfos.Count) ? sceneFormationInfos.get_Item(i) : null);
			BotGameBattleResultRow sceneRow = _1.GetSceneRow(i);
			string text = null;
			if (sceneRow != null)
			{
				if (sceneRow.DamageRank == 0)
				{
					text = StringTableId.StringTableId_PeakArenaStatistic_AttackDamageMax.GetString();
				}
				else if (sceneRow.DamageRank == 1)
				{
					text = StringTableId.StringTableId_BotGameStatistic_DamageSec.GetString();
				}
				else if (sceneRow.DamageRank == 2)
				{
					text = StringTableId.StringTableId_BotGameStatistic_DamageThird.GetString();
				}
			}
			else if (charSimplestInfo != null)
			{
				text = StringTableId.StringTableId_BotGameStatistic_UnFormat.GetString();
			}
			m_itemCtrls.get_Item(i).UpdateView(charSimplestInfo, text);
			m_itemCtrls.get_Item(i).SetVisible(_1: false);
		}
	}

	public void ShowItem(int _1)
	{
		if (_1 >= 0 && _1 < m_itemCtrls.Count)
		{
			m_itemCtrls.get_Item(_1).SetVisible(_1: true);
		}
	}

	public void ShowAll()
	{
		foreach (BotGameBattleResultNameItemUICtrl itemCtrl in m_itemCtrls)
		{
			itemCtrl.SetVisible(_1: true);
		}
	}

	public void HideAll()
	{
		foreach (BotGameBattleResultNameItemUICtrl itemCtrl in m_itemCtrls)
		{
			itemCtrl.SetVisible(_1: false);
		}
	}
}
