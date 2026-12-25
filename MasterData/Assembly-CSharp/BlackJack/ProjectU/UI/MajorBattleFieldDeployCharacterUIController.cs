using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDeployCharacterUIController : ScrollItemBaseUIController
{
	private int m_characterId;

	private CharacterListItemUIController m_characterCtrl;

	[AutoBind("./HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_characterDummy;

	[AutoBind("./RankGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_roleState;

	[AutoBind("./SelectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectState;

	public event Action<int> EventOnSelect;

	public event Action<int> EventOnEquip;

	public void Refresh(StaticActor p1, int p2)
	{
		m_characterId = p1._0024IJC();
		if (m_characterCtrl != null)
		{
			CharacterShowInfo p3 = new CharacterShowInfo(p1, p2: true);
			m_characterCtrl.Initialize(p3, ItemIndex, CharacterListItemUIController.CharacterListItemType.EquipSeparator);
			m_characterCtrl.SetSelect(p1: false);
			m_characterCtrl.SetIsChuanGongActor(p1._0024qMD() == StaticActorSourceFromType.ESKongFu);
			m_characterCtrl.SetIsSpecialActor(EquipSeparatorWrapper.IsSpecialChar(p1));
		}
		m_selectState.SetToUIStateExtra((p2 != 0) ? "Select" : "Unselect");
		if (m_roleState != null)
		{
			m_roleState.SetToUIStateExtra(p2 switch
			{
				2 => "Deputy", 
				1 => "Master", 
				_ => "Empty", 
			});
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (!(m_characterDummy == null))
		{
			GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), m_characterDummy);
			m_characterCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p);
			if (!(m_characterCtrl == null))
			{
				CharacterListItemUIController characterCtrl = m_characterCtrl;
				characterCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnSelect));
				CharacterListItemUIController characterCtrl2 = m_characterCtrl;
				characterCtrl2.EventOnCheckBtnClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterCtrl2.EventOnCheckBtnClick, new Action<CharacterListItemUIController>(OnEquip));
				m_characterCtrl.SetCheckBtnActive(p1: true);
			}
		}
	}

	private void OnSelect(CharacterListItemUIController p1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(m_characterId);
		}
	}

	private void OnEquip(CharacterListItemUIController p1)
	{
		if (EventOnEquip != null)
		{
			EventOnEquip(m_characterId);
		}
	}

	public override void Clear()
	{
		PoolObject component = GetComponent<PoolObject>();
		if (component != null)
		{
			component.EventOnScrollCellIndex -= ScrollCellIndex;
		}
		if (m_characterCtrl != null)
		{
			CharacterListItemUIController characterCtrl = m_characterCtrl;
			characterCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Remove(characterCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnSelect));
			CharacterListItemUIController characterCtrl2 = m_characterCtrl;
			characterCtrl2.EventOnCheckBtnClick = (Action<CharacterListItemUIController>)Delegate.Remove(characterCtrl2.EventOnCheckBtnClick, new Action<CharacterListItemUIController>(OnEquip));
			m_characterCtrl.Clear();
			m_characterCtrl = null;
		}
		EventOnSelect = null;
		EventOnEquip = null;
		RegisterItemNeedFillEvent(null);
		base.Clear();
	}
}
