using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardHandInvokeBtnUI : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./IconGroup1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftManaText;

	[AutoBind("./IconGroup3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftCardInDeckText;

	[AutoBind("./IconGroup2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftCardInHandYext;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodButton.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public static BattleCardHandInvokeBtnUI Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleCardHandInvokeBtnUI>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodButton.prefab"), p1));
	}

	public void ShowOrHide(bool p1, bool p2)
	{
		m_mainUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: false);
	}

	public void UpdateUI()
	{
		m_leftManaText.text = BattleCardGameHelper.CardGameCurrentCostLeft().ToString();
		m_leftCardInDeckText.text = BattleCardGameHelper.CardGameDeckLeftCardNum().ToString();
		m_leftCardInHandYext.text = Singleton<SouShenBattleClientManager>.Instance.GetHandCardList(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId).Count.ToString();
	}
}
