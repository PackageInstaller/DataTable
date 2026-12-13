using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public abstract class HallCharActorBase : HomeActorBase, IPointerClickHandler, IEventSystemHandler
{
	public GameObject m_hudRoot;

	public NormalSceneActor m_chrObj;

	protected static string m_defaultAnimName = "idle";

	public int CharId { get; protected set; }

	public HallCharSlotSetting HallCharSlotSetting { get; protected set; }

	protected void Init(HallCharSlotSetting _1)
	{
		HallCharSlotSetting = _1;
		HallCharSlotSetting.Init(this);
		m_chrObj = gameObject.GetComponent<NormalSceneActor>();
		OnInit();
	}

	public void OnPointerClick(PointerEventData _1)
	{
		PointClick();
	}

	public virtual void PointClick()
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.Hall_MonsterCharClick, HallCharSlotSetting);
	}

	public override void Stop()
	{
		base.Stop();
		m_chrObj.UnInitialize();
		CharId = 0;
		m_hudRoot = null;
		HallCharSlotSetting.Init(null);
		Object.DestroyImmediate(this);
		SceneActorUtility.DespawnTransform(m_chrObj.transform);
		m_chrObj = null;
	}

	public virtual GameObject HudRoot()
	{
		if (m_chrObj == null)
		{
			return null;
		}
		if (m_hudRoot != null)
		{
			return m_hudRoot;
		}
		if (m_chrObj.isActiveAndEnabled)
		{
			CharacterBoneBinder boneBinder = m_chrObj.BoneBinder;
			if (boneBinder != null)
			{
				m_hudRoot = boneBinder.Head.gameObject;
			}
		}
		if (m_hudRoot == null)
		{
			m_hudRoot = m_chrObj.transform.Find("HudRoot").gameObject;
			if (m_hudRoot == null)
			{
				GameObject gameObject = GameObjectUtility.FindChildGameObject_R(m_chrObj.gameObject, "HudRoot");
				if (gameObject != null)
				{
					m_hudRoot = gameObject;
				}
			}
		}
		if (m_hudRoot == null)
		{
			m_hudRoot = m_chrObj.gameObject;
		}
		return m_hudRoot;
	}
}
