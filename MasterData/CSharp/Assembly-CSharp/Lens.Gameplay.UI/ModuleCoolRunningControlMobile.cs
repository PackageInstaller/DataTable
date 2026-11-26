using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCoolRunningControlMobile : UIModule
{
	protected const string ON_DOWN_LOCK = "onDown_Lock";

	protected const string ON_UP_LOCK = "onUp_Lock";

	protected const string ON_DOWN_FLY_UP = "onDown_flyUp";

	protected const string ON_UP_FLY_UP = "onUp_flyUp";

	protected const string ON_DOWN_FLY_DOWN = "onDown_flyDown";

	protected const string ON_UP_FLY_DOWN = "onUp_flyDown";

	protected LButtonBinderWrap<UnityAction> m_onDownLock;

	protected LButtonBinderWrap<UnityAction> m_onUpLock;

	protected LDragButtonBinderWrap<UnityAction> m_onDownFlyUp;

	protected LDragButtonBinderWrap<UnityAction> m_onUpFlyUp;

	protected LDragButtonBinderWrap<UnityAction> m_onDownFlyDown;

	protected LDragButtonBinderWrap<UnityAction> m_onUpFlyDown;

	protected const string TRANS_ATTACK = "transAttack";

	protected const string TRANS_RUSH_SKILL = "transRushSkill";

	protected const string TRANS_STORE_ATTACK = "transStoreAttack";

	protected const string TRANS_DODGE = "transDodge";

	protected const string ATTACK_MOUNT_ANIMATION = "attack_mount_animation";

	protected const string TRANS_LOCK = "transLock";

	protected const string BG_UNLOCK = "bg_unlock";

	protected const string BG_LOCK = "bg_lock";

	protected const string JOYSTICK = "joystick";

	protected RectTransform m_transAttack;

	protected RectTransform m_transRushSkill;

	protected RectTransform m_transStoreAttack;

	protected RectTransform m_transDodge;

	protected Animation m_attackMountAnimation;

	protected RectTransform m_transLock;

	protected RectTransform m_bgUnlock;

	protected RectTransform m_bgLock;

	protected LJoystick m_joystick;

	private LJoystick _oldJoystick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transAttack = bind.GetComponent<RectTransform>("transAttack");
		m_transRushSkill = bind.GetComponent<RectTransform>("transRushSkill");
		m_transStoreAttack = bind.GetComponent<RectTransform>("transStoreAttack");
		m_transDodge = bind.GetComponent<RectTransform>("transDodge");
		m_attackMountAnimation = bind.GetComponent<Animation>("attack_mount_animation");
		m_transLock = bind.GetComponent<RectTransform>("transLock");
		m_bgUnlock = bind.GetComponent<RectTransform>("bg_unlock");
		m_bgLock = bind.GetComponent<RectTransform>("bg_lock");
		m_joystick = bind.GetComponent<LJoystick>("joystick");
		m_onDownLock = new LButtonBinderWrap<UnityAction>("onDown_Lock", bind);
		m_onUpLock = new LButtonBinderWrap<UnityAction>("onUp_Lock", bind);
		m_onDownFlyUp = new LDragButtonBinderWrap<UnityAction>("onDown_flyUp", bind);
		m_onUpFlyUp = new LDragButtonBinderWrap<UnityAction>("onUp_flyUp", bind);
		m_onDownFlyDown = new LDragButtonBinderWrap<UnityAction>("onDown_flyDown", bind);
		m_onUpFlyDown = new LDragButtonBinderWrap<UnityAction>("onUp_flyDown", bind);
	}

	public override void Created()
	{
		AddModule<ModuleCoolRunningSkillBtnPC, GameObject>(this, bind.GetComponent<RectTransform>("transAttack").gameObject);
		AddModule<ModuleCoolRunningJumpBtnPC, GameObject>(this, bind.GetComponent<RectTransform>("transDodge").gameObject);
		if (moduleCtrl == null)
		{
			moduleCtrl = new UIModulesCtrl(this);
			moduleCtrl.Init();
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_oldJoystick = JoystickManager.GetPlayerJoystick();
		JoystickManager.SetPlayerJoystick(bind.GetComponent<LJoystick>("joystick"));
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnHide()
	{
		base.OnHide();
		JoystickManager.ResetJoyState();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (_oldJoystick != null)
		{
			JoystickManager.SetPlayerJoystick(_oldJoystick);
			_oldJoystick = null;
		}
		ClearAllModules();
	}
}
