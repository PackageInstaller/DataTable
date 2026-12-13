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
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath);
		if (m_attachRoot == null)
		{
			m_attachRoot = base.gameObject.FindChild("AttachRoot");
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, m_attachRoot.transform);
		m_actorCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject2);
		CharacterListItemUIController actorCtrl = m_actorCtrl;
		actorCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnActorItemClick));
	}

	public void UpdateView(int _1, bool _1 = false)
	{
		m_actorId = _1;
		StaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1) as StaticActor;
		CharacterShowInfo characterShowInfo = new CharacterShowInfo(staticActor);
		m_actorCtrl.Initialize(characterShowInfo, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
		SetFragmentCount(staticActor, _1);
	}

	public void SetConditionText(int _1, int _1)
	{
		StaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(actorId) as StaticActor;
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Condition);
		m_condText.SetTextSafely(string.Format(text + "：{0}", _1));
		string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ExtraScore);
		m_bonusText.SetTextSafely(string.Format(text2 + "：{0}", _1 - _1));
		if (staticActor != null)
		{
			string text3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CombatCapability);
			m_powerText.SetTextSafely(string.Format(text3 + "：{0}", staticActor._0024GfC()));
		}
		m_idText.SetTextSafely($"Id：{m_actorId}");
	}

	public void SetSelect(bool _1)
	{
		SetState(_1 ? EState.Selected : EState.Normal);
	}

	public void ShowRecommendIcon(bool _1)
	{
		if (!(m_actorCtrl == null))
		{
			m_actorCtrl.m_recommendGo.SetActiveSafely(_1);
		}
	}

	private void OnActorItemClick(CharacterListItemUIController _1)
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_actorId);
		}
	}

	private void SetState(EState _1, bool _1 = false, bool _1 = true, Action<bool> _1 = null)
	{
		if (gameObject.activeSelf)
		{
			m_mainStateCtrl = gameObject.GetComponent<CommonUIStateController>();
			m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1), _1, _1, _1);
		}
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Normal => "Normal", 
			EState.Selected => "Engaged", 
			_ => string.Empty, 
		};
	}

	private void SetFragmentCount(StaticActor _1, bool _1 = false)
	{
		if (!(m_fragmentStateCtrl == null) && !(m_fragmentCount == null))
		{
			int num = _1._0024FbC();
			if (!_1 || _1._0024dGd())
			{
				m_fragmentStateCtrl.SetToUIStateExtra("Disappear");
				return;
			}
			int num2 = _1._0024QeC();
			ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num2);
			int num3 = configDataCharacterStarGrowInfo.UpStarCounts.get_Item(num - 1);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCharacterStarGrowInfo.ComposeAndUpStarItemId);
			string rarityStateName = UIUtility.GetRarityStateName(configDataItemInfo.Rarity);
			int num4 = GameStaticVar.gamePlayer._0024MOd(configDataItemInfo.ID, configDataItemInfo.ItemType);
			string text = string.Format(WhiteColor, num4, num3);
			m_fragmentCount.SetTextSafely(text);
			m_fragmentStateCtrl.SetToUIStateExtra(rarityStateName);
		}
	}
}
