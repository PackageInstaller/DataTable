using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateDispatchStartUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgImage;

	[AutoBind("./LeaderHeroDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_leaderWrap;

	[AutoBind("./LeaderHeroDummy1/Image", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActor m_leaderImageActor;

	[AutoBind("./HeroDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_memberWrap1;

	[AutoBind("./HeroDummy2/Image", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActor m_memberImageActor1;

	[AutoBind("./HeroDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_memberWrap2;

	[AutoBind("./HeroDummy3/Image", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActor m_memberImageActor2;

	[AutoBind("./HeroDummy4", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_memberWrap3;

	[AutoBind("./HeroDummy4/Image", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActor m_memberImageActor3;

	private const int m_memberStartIndex = 1;

	public Action actionOnEnd;

	private float[] m_actorStartTime = new float[4] { 0.5f, 1.0899999f, 1.3f, 1.5f };

	private float m_successStartTime = 2f;

	private List<FlatActorWrap> m_actorWrapList = new List<FlatActorWrap>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitActorWrap(m_leaderWrap, m_leaderImageActor);
		InitActorWrap(m_memberWrap1, m_memberImageActor1);
		InitActorWrap(m_memberWrap2, m_memberImageActor2);
		InitActorWrap(m_memberWrap3, m_memberImageActor3);
	}

	private void InitActorWrap(FlatActorWrap _1, FlatActor _1)
	{
		_1.Init(_1);
		m_actorWrapList.Add(_1);
	}

	public void UpdateView(DistrictType _1, int _1, IList<int> _1)
	{
		ConfigDataDistrictInfo configDataDistrictInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo((int)_1);
		if (configDataDistrictInfo != null)
		{
			m_bgImage.sprite = AssetUtility.GetSprite(configDataDistrictInfo.BackgroundPath);
		}
		m_leaderWrap.SetSkinedActor(_1, EFlatActorRootType.DelegateDispatch);
		for (int i = 1; i < m_actorWrapList.Count; i++)
		{
			if (i - 1 < _1.Count)
			{
				int num = _1.get_Item(i - 1);
				m_actorWrapList.get_Item(i).SetSkinedActor(num, EFlatActorRootType.DelegateDispatch);
				Singleton<TimerManager>.Instance.Start(m_actorStartTime[i], () =>
				{
					AudioPlayUtility.PlaySoundIndependently("UI_ShanHeZhi_CharacterSlideIn");
				});
			}
			else
			{
				m_actorWrapList.get_Item(i).SetEmpty();
			}
		}
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, OnShowEnd);
		AudioPlayUtility.PlaySoundIndependently("UI_ShanHeZhi_PaiQianBegin");
	}

	public void ClearActorWraps()
	{
		for (int i = 0; i < m_actorWrapList.Count; i++)
		{
			m_actorWrapList.get_Item(i).ClearCachedRes();
		}
	}

	private void OnShowEnd(bool _1)
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
	}
}
