using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleDungeonEntrustEntranceAreaEntrust : ModuleDungeonEntrustEntranceBase
{
	protected const string ACTIVE_ENTRANCE_ROOT = "active_entrance_root";

	protected GameObjectBinderWrapBool m_activeEntranceRoot;

	protected const string TRAN_MAIN_ENTRUST = "tran_main_entrust";

	protected const string TRAN_INTRODUCTORY_TRAINING = "tran_introductory_training";

	protected const string TRAN_WEEKLY_BOSS = "tran_weekly_boss";

	protected const string TRAN_DAILY_MATERIAL = "tran_daily_material";

	protected const string ANIMATION = "animation";

	protected RectTransform m_tranMainEntrust;

	protected RectTransform m_tranIntroductoryTraining;

	protected RectTransform m_tranWeeklyBoss;

	protected RectTransform m_tranDailyMaterial;

	protected Animation m_animation;

	private const string INIT_ANIM_NAME = "anim_entrustEntranceArea_init";

	private const string OPEN_ANIM_NAME = "anim_entrustEntranceArea_open";

	private const string CLOSE_ANIM_NAME = "anim_entrustEntranceArea_close";

	private const string SHOW_ANIM_NAME = "anim_entrustEntranceArea_show";

	private const string HIDE_ANIM_NAME = "anim_entrustEntranceArea_hide";

	private const string CHANGE_LEFT_ANIM_NAME = "anim_entrustEntranceArea_changeL";

	private const string CHANGE_RIGHT_ANIM_NAME = "anim_entrustEntranceArea_changeR";

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranMainEntrust = bind.GetComponent<RectTransform>("tran_main_entrust");
		m_tranIntroductoryTraining = bind.GetComponent<RectTransform>("tran_introductory_training");
		m_tranWeeklyBoss = bind.GetComponent<RectTransform>("tran_weekly_boss");
		m_tranDailyMaterial = bind.GetComponent<RectTransform>("tran_daily_material");
		m_animation = bind.GetComponent<Animation>("animation");
		m_activeEntranceRoot = new GameObjectBinderWrapBool("active_entrance_root", bind);
	}

	public override void EnterOtherPage()
	{
		m_activeEntranceRoot.Value = false;
	}

	public override void ReturnToEntrancePage()
	{
		m_activeEntranceRoot.Value = true;
		if ((bool)navigationBinding)
		{
			navigationBinding.ResetCurrentArea();
		}
	}

	protected override void SetEntranceTranList()
	{
		entranceTranList.Clear();
		entranceTranList.Add(m_tranMainEntrust);
		entranceTranList.Add(m_tranIntroductoryTraining);
		entranceTranList.Add(m_tranWeeklyBoss);
		entranceTranList.Add(m_tranDailyMaterial);
	}

	public override void PlayTabChange(bool isLeft)
	{
		if ((bool)m_animation)
		{
			m_animation.Play(isLeft ? "anim_entrustEntranceArea_changeL" : "anim_entrustEntranceArea_changeR");
		}
	}

	public override void PlayLifeCycle(EUIStatus status)
	{
		if ((bool)m_animation)
		{
			m_animation.Play(_GetAnimNameByUIState(status));
		}
	}

	public override void InitAnim()
	{
		if ((bool)m_animation)
		{
			m_animation.Play("anim_entrustEntranceArea_init");
		}
	}

	private string _GetAnimNameByUIState(EUIStatus status)
	{
		return status switch
		{
			EUIStatus.Opened => "anim_entrustEntranceArea_open", 
			EUIStatus.Closed => "anim_entrustEntranceArea_close", 
			EUIStatus.Showed => "anim_entrustEntranceArea_show", 
			EUIStatus.Hide => "anim_entrustEntranceArea_hide", 
		};
	}
}
