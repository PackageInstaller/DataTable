using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectHeroListUIController : UIControllerBase
{
	private class ShowInfoCompare : IComparer<CharacterShowInfo>
	{
		public int Compare(CharacterShowInfo _1, CharacterShowInfo _1)
		{
			if (_1 == null)
			{
				return -1;
			}
			if (_1 == null)
			{
				return 1;
			}
			int num = _1.m_info._0024dJC() - _1.m_info._0024dJC();
			if (num != 0)
			{
				return num;
			}
			return _1.m_info._0024MIC() - _1.m_info._0024MIC();
		}
	}

	private readonly List<CharacterShowInfo> m_showInfoList = new List<CharacterShowInfo>(128);

	private readonly List<CharacterListItemUIController> m_itemCtrlList = new List<CharacterListItemUIController>(128);

	private Dictionary<int, int> m_slot2CharDic = new Dictionary<int, int>();

	private readonly HashSet<int> m_selectedCharIdSet = new HashSet<int>();

	private readonly ShowInfoCompare m_sortByPower = new ShowInfoCompare();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_loopScrollRect;

	[AutoBind("./Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objectPool;

	public event Action<int> EventOnShowCharacterDetail;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PoolInfo poolInfoByName = m_objectPool.GetPoolInfoByName(m_loopScrollRect.prefabPoolName);
		(poolInfoByName.prefab = GameObjectInstanteUtil.Instantiate(poolInfoByName.prefab, m_loopScrollRect.transform)).SetActiveSafely(_1: false);
		m_objectPool.EventOnPoolObjectCreated += OnCreateObject;
		m_objectPool.CreatePools();
	}

	public void UpdateView(bool _1)
	{
		m_selectedCharIdSet.Clear();
		GameStaticVar.gamePlayer._0024kDe(ref m_slot2CharDic);
		foreach (KeyValuePair<int, int> item in m_slot2CharDic)
		{
			m_selectedCharIdSet.Add(item.Value);
		}
		GameStaticVar.gamePlayer._0024jDe(ref m_slot2CharDic);
		foreach (KeyValuePair<int, int> item2 in m_slot2CharDic)
		{
			m_selectedCharIdSet.Add(item2.Value);
		}
		int num = 0;
		foreach (IStaticActor item3 in GameStaticVar.gamePlayer._0024Yde())
		{
			if (item3 is StaticActor staticActor && !m_selectedCharIdSet.Contains(staticActor._0024MIC()))
			{
				if (num < m_showInfoList.Count)
				{
					m_showInfoList.get_Item(num)._0024YSb(staticActor);
				}
				else
				{
					m_showInfoList.Add(new CharacterShowInfo(staticActor, _1: true));
				}
				num++;
			}
		}
		m_showInfoList.Sort(0, num, m_sortByPower);
		m_loopScrollRect.totalCount = num;
		m_loopScrollRect.RefillCells((!_1) ? m_loopScrollRect.StartItemIndex : 0, _1);
	}

	private void OnCreateObject(string _1, GameObject _1)
	{
		CharacterListItemUIController characterListItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(_1);
		characterListItemUIController.Init();
		characterListItemUIController.RegisterItemClickEvent(OnClickItem);
		characterListItemUIController.RegisterItemNeedFillEvent(OnFillItem);
		characterListItemUIController.EventOnCheckBtnClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterListItemUIController.EventOnCheckBtnClick, new Action<CharacterListItemUIController>(OnClickHeroCheckBtn));
		m_itemCtrlList.Add(characterListItemUIController);
	}

	private void OnClickItem(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			OnClickHeroCheckBtn(characterListItemUIController);
		}
	}

	private void OnFillItem(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			int num = characterListItemUIController.ItemIndex();
			if (num < m_showInfoList.Count)
			{
				CharacterShowInfo characterShowInfo = m_showInfoList.get_Item(num);
				characterListItemUIController.Initialize(characterShowInfo, num, CharacterListItemUIController.CharacterListItemType.MonterRiver);
				characterListItemUIController.SetCheckBtnActive(_1: true);
			}
		}
	}

	private void OnClickHeroCheckBtn(CharacterListItemUIController _1)
	{
		int num = _1.ShowInfo.m_info._0024MIC();
		if (EventOnShowCharacterDetail != null && num > 0)
		{
			EventOnShowCharacterDetail(num);
		}
	}
}
