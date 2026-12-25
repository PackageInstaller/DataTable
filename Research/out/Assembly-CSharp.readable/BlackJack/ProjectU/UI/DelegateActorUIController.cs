using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateActorUIController : ScrollItemBaseUIController
{
	public enum EState
	{
		Normal,
		Selected
	}

	private readonly string WhiteColor = "{0}/{1}";

	private readonly string RedColor = "<color=red>{0}</color>/{1}";

	private readonly string GreenColor = "<color=\"#00ff00\">{0}</color>/{1}";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainStateCtrl;

	[AutoBind("./AttachRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_attachRoot;

	[AutoBind("./DebugRoot", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_debugRoot;

	[AutoBind("./DebugRoot/Cond", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_condText;

	[AutoBind("./DebugRoot/Bonus", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_bonusText;

	[AutoBind("./DebugRoot/Power", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_powerText;

	[AutoBind("./DebugRoot/Id", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_idText;

	[AutoBind("./Splinter", AutoBindAttribute.InitState.NotInit, true)]
	protected CommonUIStateController m_fragmentStateCtrl;

	[AutoBind("./Splinter/Text (1)", AutoBindAttribute.InitState.NotInit, true)]
	protected Text m_fragmentCount;

	public Action<int> actionOnClicked;

	private CharacterListItemUIController m_actorCtrl;

	private int m_actorId;

	public int actorId => m_actorId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath);
		if (m_attachRoot == null)
		{
			m_attachRoot = gameObject.FindChild("AttachRoot");
		}
		GameObject p2 = GameObjectInstanteUtil.Instantiate(p, m_attachRoot.transform);
		m_actorCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p2);
		CharacterListItemUIController actorCtrl = m_actorCtrl;
		actorCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnActorItemClick));
	}

	public void UpdateView(int p1, bool p2 = false)
	{
		m_actorId = p1;
		StaticActor p3 = GameStaticVar.gamePlayer._0024snD(p1) as StaticActor;
		CharacterShowInfo p4 = new CharacterShowInfo(p3);
		m_actorCtrl.Initialize(p4, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
		SetFragmentCount(p3, p2);
	}

	public void SetConditionText(int p1, int p2)
	{
		StaticActor staticActor = GameStaticVar.gamePlayer._0024snD(actorId) as StaticActor;
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Condition);
		m_condText.SetTextSafely(string.Format(text + "：{0}", p1));
		string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_ExtraScore);
		m_bonusText.SetTextSafely(string.Format(text2 + "：{0}", p2 - p1));
		if (staticActor != null)
		{
			string text3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatCapability);
			m_powerText.SetTextSafely(string.Format(text3 + "：{0}", staticActor._0024AKC()));
		}
		m_idText.SetTextSafely($"Id：{m_actorId}");
	}

	public void SetSelect(bool p1)
	{
		SetState(p1 ? EState.Selected : EState.Normal);
	}

	public void ShowRecommendIcon(bool p1)
	{
		if (!(m_actorCtrl == null))
		{
			m_actorCtrl.m_recommendGo.SetActiveSafely(p1);
		}
	}

	private void OnActorItemClick(CharacterListItemUIController p1)
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_actorId);
		}
	}

	private void SetState(EState p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		if (gameObject.activeSelf)
		{
			m_mainStateCtrl = gameObject.GetComponent<CommonUIStateController>();
			m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1), p2, p3, p4);
		}
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Normal => "Normal", 
			EState.Selected => "Engaged", 
			_ => string.Empty, 
		};
	}

	private void SetFragmentCount(StaticActor p1, bool p2 = false)
	{
		if (!(m_fragmentStateCtrl == null) && !(m_fragmentCount == null))
		{
			int num = p1._0024xgC();
			if (!p2 || p1._0024Hmd())
			{
				m_fragmentStateCtrl.SetToUIStateExtra("Disappear");
				return;
			}
			int p3 = p1._0024IJC();
			ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p3);
			int num2 = configDataCharacterStarGrowInfo.UpStarCounts.get_Item(num - 1);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCharacterStarGrowInfo.ComposeAndUpStarItemId);
			string rarityStateName = UIUtility.GetRarityStateName(configDataItemInfo.Rarity);
			int num3 = GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType);
			string p4 = string.Format(WhiteColor, num3, num2);
			m_fragmentCount.SetTextSafely(p4);
			m_fragmentStateCtrl.SetToUIStateExtra(rarityStateName);
		}
	}
}
