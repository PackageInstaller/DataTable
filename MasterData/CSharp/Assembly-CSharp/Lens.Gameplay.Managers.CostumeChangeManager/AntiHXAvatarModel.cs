using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class AntiHXAvatarModel : AvatarModelBase
{
	private const int SLOT_SPINE1 = 0;

	private const int SLOT_HIPS = 1;

	private const int SLOT_COUNT = 2;

	private static readonly string[] s_nodeNames = new string[2] { "pre_light_Spine1", "pre_light_Hips" };

	private readonly Transform[] m_nodes = new Transform[2];

	private bool m_nodesDirty = true;

	public override string modelName => "AntiHXAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Addition;

	public override void OnInitialize()
	{
		Refresh();
	}

	public override void OnEnable()
	{
		base.OnEnable();
		Refresh();
	}

	public override void OnDestroy()
	{
		for (int i = 0; i < 2; i++)
		{
			m_nodes[i] = null;
		}
		m_nodesDirty = true;
	}

	public override void OnMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
		switch (eve)
		{
		case EAvatarEvent.BoneInitialized:
			m_nodesDirty = true;
			Refresh();
			break;
		case EAvatarEvent.BoneUpdated:
			m_nodesDirty = true;
			Refresh();
			break;
		}
	}

	public void Refresh()
	{
		if (!isEnable)
		{
			return;
		}
		ResolveNodes();
		bool flag = ShouldShow();
		for (int i = 0; i < 2; i++)
		{
			Transform transform = m_nodes[i];
			if ((bool)transform && transform.gameObject.activeSelf != flag)
			{
				transform.gameObject.SetActive(flag);
			}
		}
	}

	private bool ShouldShow()
	{
		if (Application.isPlaying && !Lens.Gameplay.Managers.I18NManager.I18NManager.AntiHXEnabled)
		{
			return IsProxyValid();
		}
		return false;
	}

	private static bool IsProxyValid()
	{
		if (IsIn3CScene())
		{
			return InUIScene();
		}
		return true;
	}

	private static bool IsIn3CScene()
	{
		switch (AzurWorld.proxyCenter?.curWorldType)
		{
		case EWorldType.World:
		case EWorldType.Dungeon:
		case EWorldType.MultipleWorld:
		case EWorldType.Rogue:
		case EWorldType.Interim:
		case EWorldType.MultiDungeon:
		case EWorldType.KiboDuel:
		case EWorldType.BigBattleWorld:
		case EWorldType.LevelSimulator:
		case EWorldType.StorySimulator:
		case EWorldType.KiboDuelSimulator:
		case EWorldType.PurifySimulator:
		case EWorldType.NestCoop:
		case EWorldType.PopperParty:
		case EWorldType.Abyss:
		case EWorldType.CulTrial:
		case EWorldType.CulMain:
		case EWorldType.WhiteBox:
		case EWorldType.Prologue:
			return true;
		default:
			return false;
		}
	}

	private static bool InUIScene()
	{
		return !UISceneManager.GetSceneActive();
	}

	private void ResolveNodes()
	{
		if (m_nodesDirty)
		{
			m_nodesDirty = false;
			for (int i = 0; i < 2; i++)
			{
				Transform slotBone = GetSlotBone(i);
				m_nodes[i] = (slotBone ? slotBone.Find(s_nodeNames[i]) : null);
			}
		}
	}

	private Transform GetSlotBone(int slot)
	{
		return slot switch
		{
			0 => avatar.GetBone(BoneInfo.SPINE1.hash), 
			1 => avatar.hipsRoot, 
			_ => null, 
		};
	}
}
