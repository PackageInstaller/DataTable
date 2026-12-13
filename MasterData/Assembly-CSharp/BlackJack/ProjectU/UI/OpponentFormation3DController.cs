using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OpponentFormation3DController : UIControllerBase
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

	public override void Clear()
	{
		base.Clear();
		CloseOpponent3DInfoPanel();
		m_dummyParents.Clear();
		m_newCharacterManager.Clear();
	}

	public void Update3DInfo(List<CharInstanceInfo> _1, bool _1)
	{
		if (_1)
		{
			int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_ArenaMysteryOpponentHero_1);
			m_actorDic.Add(num, AddActor(num, 0, 0, _1: true, m_dummyParents.get_Item(0)));
			num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_ArenaMysteryOpponentHero_2);
			m_actorDic.Add(num, AddActor(num, 0, 0, _1: true, m_dummyParents.get_Item(1)));
			num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_ArenaMysteryOpponentHero_3);
			m_actorDic.Add(num, AddActor(num, 0, 0, _1: true, m_dummyParents.get_Item(2)));
			num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_ArenaMysteryOpponentHero_4);
			m_actorDic.Add(num, AddActor(num, 0, 0, _1: true, m_dummyParents.get_Item(3)));
			num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_ArenaMysteryOpponentHero_5);
			m_actorDic.Add(num, AddActor(num, 0, 0, _1: true, m_dummyParents.get_Item(4)));
		}
		else
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
			for (int i = 0; i < _1.Count; i++)
			{
				m_actorDic.Add(_1.get_Item(i).m_charId, AddActor(_1.get_Item(i).m_charId, _1.get_Item(i).m_currentSkin, _1.get_Item(i).m_weapon.Grade, _1: false, m_dummyParents.get_Item(i)));
			}
		}
	}

	public void CloseOpponent3DInfoPanel()
	{
		if (m_actorDic.Count > 0)
		{
			foreach (KeyValuePair<int, NormalSceneActor> item in m_actorDic)
			{
				MonoSingleton<CharacterResourceManager>.Instance.RemoveCharacter(item.Value.CharacterShowInfo.ID);
				item.Value.UnInitialize();
				SceneActorUtility.DespawnTransform(item.Value.transform);
			}
		}
		m_actorDic.Clear();
		m_newCharacterManager.RemoveAll();
	}

	private NormalSceneActor AddActor(int _1, int _1, int _1, bool _1, Transform _1)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, _1, _1, _1);
		normalSceneActor.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
		normalSceneActor.SceneActorMaterialHandle.IsBlack = _1;
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		m_newCharacterManager.AddActor(_1, normalSceneActor);
		return normalSceneActor;
	}

	private void Update()
	{
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}
}
