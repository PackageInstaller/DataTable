using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldSuppliesGroupUIController : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/OB75SuppliesGroupUIPrefab.prefab";

	private int m_maxSupply;

	[AutoBind("./Top/Value/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_supplyText;

	[AutoBind("./Top/Value", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_supplyState;

	[AutoBind("./Top/Round/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_turnCostText;

	[AutoBind("./Top/Value/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	public static MajorBattleFieldSuppliesGroupUIController Create(Transform p1)
	{
		MajorBattleFieldSuppliesGroupUIController majorBattleFieldSuppliesGroupUIController = GameObjectUtility.AddControllerToGameObject<MajorBattleFieldSuppliesGroupUIController>(GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/OB75SuppliesGroupUIPrefab.prefab"), p1, p3: false));
		majorBattleFieldSuppliesGroupUIController.InitSupply();
		return majorBattleFieldSuppliesGroupUIController;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_explainButton.OnClick.AddListener(OnExplainClick);
	}

	public void InitSupply()
	{
		if (!(Singleton<BattleManager>.Instance.mainBattle._0024HWA().m_extraInfo is BattleRecordMajorBattleFieldExtraInfo battleRecordMajorBattleFieldExtraInfo))
		{
			this.SetActiveSafely(p2: false);
			return;
		}
		m_maxSupply = GameStaticVar.gamePlayer._0024pDe(battleRecordMajorBattleFieldExtraInfo.m_entryId)?.MaxSupply ?? ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(battleRecordMajorBattleFieldExtraInfo.m_entryId).MaxSupply;
		RefreshTurnCost();
	}

	public void RefreshTurnCost()
	{
		if (Singleton<BattleManager>.Instance.mainBattle is Battle4MajorBattleField battle4MajorBattleField)
		{
			m_supplyText.SetTextSafely(battle4MajorBattleField.CurrentSupply.ToString());
			m_supplyState.SetToUIStateExtra(GetSupplyColor(battle4MajorBattleField.CurrentSupply, m_maxSupply));
			m_turnCostText.SetTextSafely("-" + battle4MajorBattleField._0024szA(Math.Max(1, BattleStaticVar.curTurnNum)));
		}
	}

	public static string GetSupplyColor(int p1, int p2)
	{
		if (p2 <= 0)
		{
			return "Red";
		}
		long num = (long)p1 * 100L;
		if (num > (long)p2 * 80L)
		{
			return "Green";
		}
		if (num > (long)p2 * 60L)
		{
			return "LightGreen";
		}
		if (num > (long)p2 * 40L)
		{
			return "Yellow";
		}
		if (num <= (long)p2 * 20L)
		{
			return "Red";
		}
		return "Orange";
	}

	private void OnExplainClick()
	{
		MajorBattleFieldBattleSupplyUITask.Show();
	}
}
