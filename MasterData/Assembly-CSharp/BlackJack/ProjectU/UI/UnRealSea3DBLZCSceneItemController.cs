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

	private void OnClick(GameObject p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	public void SetSceneItemInfo(Camera p1, UnRealSea3DBLZCSceneItemInfo p2)
	{
		SceneItemInfo = p2;
		LayerCamera = p1;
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

	public void Interaction(Action p1)
	{
		m_sceneRoot.SetActiveSafely(p2: false);
		m_tagStateCtrl.SetToUIStateExtra("interaction", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void UnlockOpen(Action p1)
	{
		if (null != m_rootCtrl && m_rootCtrl.GetUIStateDescByName("unlockOpen") != null)
		{
			m_rootCtrl.SetToUIStateExtra("unlockOpen", p2: false, p3: true, (bool flag) =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		}
		else if (p1 != null)
		{
			p1();
		}
	}

	public void TestForArt(string p1)
	{
		if (p1 == "interaction")
		{
			Interaction(null);
			return;
		}
		m_sceneRoot.SetActiveSafely(p2: true);
		m_tagStateCtrl.SetToUIStateExtra(p1);
	}
}
