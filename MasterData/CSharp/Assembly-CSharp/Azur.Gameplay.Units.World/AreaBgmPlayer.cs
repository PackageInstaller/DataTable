using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class AreaBgmPlayer : WorldUnit
{
	public const string WORLD_MAP_BGM_PARAM_NAME = "bgmEventName";

	public static readonly HashSet<EWorldType> validWorldTypes = new HashSet<EWorldType>
	{
		EWorldType.Dungeon,
		EWorldType.Abyss,
		EWorldType.Rogue,
		EWorldType.MultiDungeon,
		EWorldType.CulTrial
	};

	private bool m_HasPlayed;

	private bool m_SceneValid;

	private List<string> m_BgmEventNames;

	private List<AudioSourceWrap> m_EventWraps = new List<AudioSourceWrap>();

	public override string ClassName => "AreaBgmPlayer";

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		m_HasPlayed = false;
		m_SceneValid = false;
		m_BgmEventNames = AzurCollectionPool<List<string>, string>.Get();
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		if (validWorldTypes.Contains(proxyType))
		{
			m_SceneValid = true;
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		if (m_SceneValid)
		{
			m_HasPlayed = false;
			m_SceneValid = false;
			if (m_BgmEventNames != null)
			{
				m_BgmEventNames.Clear();
				AzurCollectionPool<List<string>, string>.Release(m_BgmEventNames);
				m_BgmEventNames = null;
			}
		}
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		using (new ProfilerScopeName("AreaBgmPlayer.OnWorldInstanceCreated"))
		{
			base.OnWorldInstanceCreated(worldInstance);
			if (!m_SceneValid)
			{
				return;
			}
			string value = TDWorldmapTable.GetDataNullable(WorldMapId, AzurWorld.proxyCenter.curWorldId)?.GetExpandParam("bgmEventName");
			if (!string.IsNullOrEmpty(value))
			{
				value.ToListString(m_BgmEventNames);
				if (m_BgmEventNames.Count != 0)
				{
					AudioManager.Play(m_BgmEventNames.get_Item(0));
					m_HasPlayed = true;
				}
			}
		}
	}
}
