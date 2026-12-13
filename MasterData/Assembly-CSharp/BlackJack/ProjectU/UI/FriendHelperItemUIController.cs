using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FriendHelperItemUIController : UIControllerBase
{
	public CharacterShowInfo m_showInfo;

	private CharacterListItemUIController m_helperCharCtrl;

	private readonly CharacterSkillItemUIController[] m_skillCtrls = new CharacterSkillItemUIController[3];

	[AutoBind("./AddGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_addBtn;

	[AutoBind("./HeroItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_heroItemDummy;

	[AutoBind("./ItemGroup/SkillItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_skill1Root;

	[AutoBind("./ItemGroup/SkillItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_skill2Root;

	[AutoBind("./ItemGroup/SkillItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_skill3Root;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_overallPowerText;

	private const int MaxSkillCount = 3;

	public event Action<FriendHelperItemUIController> EventOnHelperCharClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), m_heroItemDummy, _1: false);
		m_helperCharCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		CharacterListItemUIController helperCharCtrl = m_helperCharCtrl;
		helperCharCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(helperCharCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnHelperCharClick));
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset, m_skill1Root, _1: false);
		m_skillCtrls[0] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject2);
		GameObject gameObject3 = GameObjectInstanteUtil.Instantiate(asset, m_skill2Root, _1: false);
		m_skillCtrls[1] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject3);
		GameObject gameObject4 = GameObjectInstanteUtil.Instantiate(asset, m_skill3Root, _1: false);
		m_skillCtrls[2] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject4);
		m_addBtn.onClick.AddListener(() =>
		{
			OnHelperCharClick(m_helperCharCtrl);
		});
	}

	public void UpdateFriendHelperItem(CharacterShowInfo _1)
	{
		m_showInfo = _1;
		UpdateCharInfo(_1);
		UpdateOverallPower(_1?.m_info._0024GfC() ?? 0);
		UpdateSkillsInfo(_1);
	}

	private void UpdateCharInfo(CharacterShowInfo _1)
	{
		if (_1 == null)
		{
			m_heroItemDummy.SetActiveSafely(_1: false);
			return;
		}
		m_heroItemDummy.SetActiveSafely(_1: true);
		m_helperCharCtrl.Initialize(_1, 0, CharacterListItemUIController.CharacterListItemType.FriendAid);
	}

	private void UpdateOverallPower(int _1)
	{
		m_overallPowerText.text = _1.ToString();
	}

	private void UpdateSkillsInfo(CharacterShowInfo _1)
	{
		if (_1 == null)
		{
			CharacterSkillItemUIController[] skillCtrls = m_skillCtrls;
			for (int i = 0; i < skillCtrls.Length; i++)
			{
				skillCtrls[i].ShowSkillItemInfo(0, SkillTypeEnum.PassiveSkill);
			}
			return;
		}
		int num = 0;
		StaticActor info = _1.m_info;
		foreach (int item in info._0024OCC())
		{
			if (num >= 3)
			{
				break;
			}
			m_skillCtrls[num].ShowSkillItemInfo(item, SkillTypeEnum.PositiveSkill);
			num++;
		}
		foreach (int item2 in info._0024sCC())
		{
			if (num >= 3)
			{
				break;
			}
			m_skillCtrls[num].ShowSkillItemInfo(item2, SkillTypeEnum.PassiveSkill);
			num++;
		}
		if (num < 3)
		{
			for (int j = num; j < 3; j++)
			{
				m_skillCtrls[j].ShowSkillItemInfo(0, SkillTypeEnum.PassiveSkill);
			}
		}
	}

	private void OnHelperCharClick(CharacterListItemUIController _1)
	{
		if (EventOnHelperCharClick != null)
		{
			EventOnHelperCharClick(this);
		}
	}
}
