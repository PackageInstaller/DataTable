using System.Collections.Generic;
using System.Threading;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class ManagerCenter : MonoBehaviourOptimized
{
	private static List<FrameMonoModule> s_CustomFrameMgrs;

	public static int mainThreadId { get; private set; }

	public static MonoDriver MonoDriver { get; private set; }

	public static NetworkManager Network { get; private set; }

	public static ObjectPoolManager ObjectPoolMgr { get; private set; }

	public static ResManager Res { get; private set; }

	public static ProjectSettingManager ProjectSetting { get; private set; }

	public static UIManager UI { get; private set; }

	public static EntityManager Entity { get; private set; }

	public static GSceneManager Scene { get; private set; }

	public static BehaviacSettingManager Behaviac { get; private set; }

	public static AudioManager Audio { get; private set; }

	public static VideoManager Video { get; private set; }

	public static RenderManager Render { get; private set; }

	public static TimerManager Timer { get; private set; }

	public static TimelineManager Timeline { get; private set; }

	protected override void Awake()
	{
		mainThreadId = Thread.CurrentThread.ManagedThreadId;
		s_CustomFrameMgrs = new List<FrameMonoModule>();
	}

	private void Start()
	{
		InitFrameworkMgrRefs();
		InitFrameworkExtMgrRefs();
		InitAllModules();
		EnterGame();
	}

	public T GetModule<T>() where T : FrameMonoModule
	{
		T module = FrameworkEntry.GetModule<T>();
		if (!s_CustomFrameMgrs.Contains(module))
		{
			s_CustomFrameMgrs.Add(module);
		}
		return module;
	}

	private void InitAllModules()
	{
		for (int i = 0; i < s_CustomFrameMgrs.Count; i++)
		{
			s_CustomFrameMgrs.get_Item(i).Init();
		}
	}

	public void EnterGame()
	{
		for (int i = 0; i < s_CustomFrameMgrs.Count; i++)
		{
			s_CustomFrameMgrs.get_Item(i).EnterGame();
		}
	}

	private void InitFrameworkMgrRefs()
	{
		MonoDriver = FrameworkEntry.MonoDriver;
		Network = FrameworkEntry.Network;
		ObjectPoolMgr = FrameworkEntry.ObjectPoolMgr;
		Res = FrameworkEntry.Res;
		ProjectSetting = FrameworkEntry.ProjectSetting;
	}

	private void InitFrameworkExtMgrRefs()
	{
		UI = GetModule<UIManager>();
		Entity = GetModule<EntityManager>();
		Scene = GetModule<GSceneManager>();
		Behaviac = GetModule<BehaviacSettingManager>();
		Audio = GetModule<AudioManager>();
		Video = GetModule<VideoManager>();
		Render = GetModule<RenderManager>();
		Timeline = GetModule<TimelineManager>();
		Timer = Singleton<TimerManager>.Instance;
	}
}
