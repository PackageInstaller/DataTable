using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleDungeonEntrustEntranceMultiplayer : ModuleDungeonEntrustEntranceBase
{
	protected const string ACTIVE_ENTRANCE_ROOT = "active_entrance_root";

	protected GameObjectBinderWrapBool m_activeEntranceRoot;

	protected const string TRAN_TOWER = "tran_tower";

	protected const string TRAN_NEST_COOP = "tran_nest_coop";

	protected const string TRAN_PARTY = "tran_party";

	protected const string TRAN_KIBO_ARENA = "tran_kiboArena";

	protected const string ANIMATION = "animation";

	protected RectTransform m_tranTower;

	protected RectTransform m_tranNestCoop;

	protected RectTransform m_tranParty;

	protected RectTransform m_tranKiboArena;

	protected Animation m_animation;

	private const string INIT_ANIM_NAME = "anim_entrustEntranceMultilayer_init";

	private const string OPEN_ANIM_NAME = "anim_entrustEntranceMultilayer_open";

	private const string SHOW_ANIM_NAME = "anim_entrustEntranceMultilayer_show";

	private const string CHANGE_LEFT_ANIM_NAME = "anim_entrustEntranceMultilayer_changeL";

	private const string CHANGE_RIGHT_ANIM_NAME = "anim_entrustEntranceMultilayer_changeR";

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranTower = bind.GetComponent<RectTransform>("tran_tower");
		m_tranNestCoop = bind.GetComponent<RectTransform>("tran_nest_coop");
		m_tranParty = bind.GetComponent<RectTransform>("tran_party");
		m_tranKiboArena = bind.GetComponent<RectTransform>("tran_kiboArena");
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
		entranceTranList.Add(m_tranTower);
		entranceTranList.Add(m_tranNestCoop);
		entranceTranList.Add(m_tranParty);
		entranceTranList.Add(m_tranKiboArena);
	}

	public override void PlayTabChange(bool isLeft)
	{
		if ((bool)m_animation)
		{
			m_animation.Play(isLeft ? "anim_entrustEntranceMultilayer_changeL" : "anim_entrustEntranceMultilayer_changeR");
		}
	}

	public override void PlayLifeCycle(EUIStatus status)
	{
		string animation = status switch
		{
			EUIStatus.Opened => "anim_entrustEntranceMultilayer_open", 
			EUIStatus.Showed => "anim_entrustEntranceMultilayer_show", 
		};
		if ((bool)m_animation)
		{
			m_animation?.Play(animation);
		}
	}

	public override void InitAnim()
	{
		if ((bool)m_animation)
		{
			m_animation?.Play("anim_entrustEntranceMultilayer_init");
		}
	}
}
