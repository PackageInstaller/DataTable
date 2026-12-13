using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCSceneItemController : UIControllerBase
{
	public Action<UnRealSea3DBLZCSceneItemController> EventOnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rootCtrl;

	[AutoBind("./rotateRoot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_sceneRoot;

	[AutoBind("./tagRoot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_tagRoot;

	[AutoBind("./tagRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tagStateCtrl;

	public Vector3 TagRootPosition { get; private set; }

	public string ItemName { get; private set; }

	public Camera LayerCamera { get; private set; }

	public UnRealSea3DBLZCSceneItemInfo SceneItemInfo { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EventTriggerListener.Get(gameObject).onClick = OnClick;
		ItemName = transform.name;
		TagRootPosition = m_tagRoot.position;
	}

	private void OnClick(GameObject _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	public void SetSceneItemInfo(Camera _1, UnRealSea3DBLZCSceneItemInfo _1)
	{
		SceneItemInfo = _1;
		LayerCamera = _1;
	}

	public void UpdateSceneItemState()
	{
		if (SceneItemInfo != null)
		{
			m_sceneRoot.SetActiveSafely(SceneItemInfo.IsSceneVisible());
			bool flag = SceneItemInfo.IsTagVisible();
			m_tagRoot.SetActiveSafely(flag);
			if (flag)
			{
				m_tagStateCtrl.SetToUIStateExtra(SceneItemInfo.TagStateName);
			}
		}
	}

	public void Interaction(Action _1)
	{
		m_sceneRoot.SetActiveSafely(_1: false);
		m_tagStateCtrl.SetToUIStateExtra("interaction", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void UnlockOpen(Action _1)
	{
		if (null != m_rootCtrl && m_rootCtrl.GetUIStateDescByName("unlockOpen") != null)
		{
			m_rootCtrl.SetToUIStateExtra("unlockOpen", _1: false, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	public void TestForArt(string _1)
	{
		if (_1 == "interaction")
		{
			Interaction(null);
			return;
		}
		m_sceneRoot.SetActiveSafely(_1: true);
		m_tagStateCtrl.SetToUIStateExtra(_1);
	}
}
