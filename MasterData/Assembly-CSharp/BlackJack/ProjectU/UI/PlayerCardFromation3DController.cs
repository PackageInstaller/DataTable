using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PlayerCardFromation3DController : UIControllerBase
{
	private readonly Dictionary<int, NormalSceneActor> m_actorDic = new Dictionary<int, NormalSceneActor>();

	private readonly List<Transform> m_dummyParents = new List<Transform>();

	private NewCharacterManager m_newCharacterManager;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	protected Camera m_camera;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	protected BattleSceneOverlay m_sceneOverlay;

	[AutoBind("./PlatformRoot/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy1;

	[AutoBind("./PlatformRoot/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy2;

	[AutoBind("./PlatformRoot/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy3;

	[AutoBind("./PlatformRoot/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy4;

	[AutoBind("./PlatformRoot/Dummy5", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy5;

	public PlayerBusinessCardInfo CardInfo { get; set; }

	public void UpdateChracters(PlayerBusinessCardInfo p1)
	{
		CardInfo = p1;
		for (int i = 0; i < 5; i++)
		{
			CharSimplestInfo simpleInfoByIndex = GetSimpleInfoByIndex(i);
			if (simpleInfoByIndex != null && simpleInfoByIndex.CharId != 0 && !m_actorDic.ContainsKey(simpleInfoByIndex.CharId))
			{
				m_actorDic.Add(simpleInfoByIndex.CharId, AddActor(simpleInfoByIndex.CharId, simpleInfoByIndex.SkinId, simpleInfoByIndex.WeaponGrade, m_dummyParents.get_Item(i)));
			}
		}
		UpdateSceneOverLay();
	}

	public void UpdateSceneOverLay()
	{
		if (m_sceneOverlay != null)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}

	public override void Clear()
	{
		base.Clear();
		CloseOpponent3DInfoPanel();
		m_dummyParents.Clear();
	}

	public void CloseOpponent3DInfoPanel()
	{
		if (m_actorDic.Count > 0)
		{
			foreach (KeyValuePair<int, NormalSceneActor> item in m_actorDic)
			{
				item.Value.UnInitialize();
				SceneActorUtility.DespawnTransform(item.Value.transform);
			}
		}
		m_actorDic.Clear();
		m_newCharacterManager.RemoveAll();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dummyParents.Add(m_actorDummy1);
		m_dummyParents.Add(m_actorDummy2);
		m_dummyParents.Add(m_actorDummy3);
		m_dummyParents.Add(m_actorDummy4);
		m_dummyParents.Add(m_actorDummy5);
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_camera);
	}

	private void Update()
	{
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}

	private CharSimplestInfo GetSimpleInfoByIndex(int p1)
	{
		CharSimplestInfo value = null;
		if (CardInfo.DisplayCharacterDic.TryGetValue((BusinessCardDisPlayCharacterSite)p1, out value) && value.CharId != 0)
		{
			return value;
		}
		return null;
	}

	private NormalSceneActor AddActor(int p1, int p2, int p3, Transform p4)
	{
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(p1, p2, p4, p4: false);
		NormalSceneActor orAddComponent = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		orAddComponent.Initialize(p1, p3, p2);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.Euler(Vector3.zero);
		UIUtility.SetColliderEnable(orAddComponent.gameObject, p2: false);
		orAddComponent.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		m_newCharacterManager.AddActor(p1, orAddComponent);
		return orAddComponent;
	}
}
