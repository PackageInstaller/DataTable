using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldStageCharacterEventController : UIControllerBase
{
	private WayPointEventFuncType m_funcType;

	[AutoBind("./Battle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battle;

	[AutoBind("./Dialog", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialog;

	[AutoBind("./Monster", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monster;

	[AutoBind("./DirectBattle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_directBattle;

	[AutoBind("./TreasureBox", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasureBox;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_animator;

	public static WorldStageCharacterEventController CreatEventSign(Transform p1, WayPointEventFuncType p2)
	{
		WorldStageCharacterEventController worldStageCharacterEventController = null;
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/WorldMapScene/Prefabs/WorldMapHeroEvent.prefab");
		if ((bool)resource)
		{
			worldStageCharacterEventController = GameObjectUtility.AddControllerToGameObject<WorldStageCharacterEventController>(GameObjectInstanteUtil.Instantiate(resource));
			worldStageCharacterEventController.UpdateCharacterSign(p1);
			worldStageCharacterEventController.Initialize(p2);
		}
		return worldStageCharacterEventController;
	}

	public void UpdateCharacterSign(Transform p1)
	{
		gameObject.transform.SetParent(p1, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localPosition = new Vector3(0f, 1.5f, 0f);
	}

	public void Initialize(WayPointEventFuncType p1)
	{
		m_funcType = p1;
		if (m_funcType == WayPointEventFuncType.WayPointEventFuncType_Battle)
		{
			m_animator.Play("HeroEvent_Battle");
		}
		else if (m_funcType == WayPointEventFuncType.WayPointEventFuncType_Dialog)
		{
			m_animator.Play("HeroEvent_Dialog");
		}
		else if (m_funcType == WayPointEventFuncType.WayPointEventFuncType_Monster)
		{
			m_animator.Play("HeroEvent_Monster");
		}
		else if (m_funcType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle)
		{
			m_animator.Play("HeroEvent_DirectBattle");
		}
		else if (m_funcType == WayPointEventFuncType.WayPointEventFuncType_TreasureBox)
		{
			m_animator.Play("HeroEvent_TreasureBox");
		}
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		AudioPlayUtility.PlaySoundIndependently("EFT_ExclamationMark_1");
	}
}
