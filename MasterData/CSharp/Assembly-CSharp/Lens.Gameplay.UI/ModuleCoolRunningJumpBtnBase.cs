using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public abstract class ModuleCoolRunningJumpBtnBase : UIModule
{
	private const string GO_JUMP_PIC = "go_jumpPic";

	private const string GO_DOUBLE_JUMP_PIC = "go_doubleJumpPic";

	private const string TIMER_REFRESH_ICON = "refreshJumpIcon";

	protected TimerComponent m_timer;

	private bool m_lastCanDoubleJump;

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		bind.SetBool("go_jumpPic", val: true);
		bind.SetBool("go_doubleJumpPic", val: false);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_timer.AddTimer("refreshJumpIcon", (float _) =>
		{
			RefreshJumpIcon();
		}, 0.1f);
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_timer != null && m_timer.FindTimer("refreshJumpIcon"))
		{
			m_timer.RemoveTimer("refreshJumpIcon");
		}
	}

	protected virtual void RefreshJumpIcon()
	{
		bool flag = CheckCanDoubleJump();
		if (flag != m_lastCanDoubleJump)
		{
			m_lastCanDoubleJump = flag;
			bind.SetBool("go_jumpPic", !flag);
			bind.SetBool("go_doubleJumpPic", flag);
		}
	}

	protected bool TryGetJumpState(out bool isGrounded, out bool hasUsedDoubleJump)
	{
		isGrounded = false;
		hasUsedDoubleJump = false;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return false;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		isGrounded = entity.data.characterControlProperty.IsGrounded();
		hasUsedDoubleJump = (EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.data.doubleJump ?? false;
		return true;
	}

	protected bool CheckCanJump()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return false;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		if (!entity.data.characterControlProperty.IsGrounded())
		{
			return false;
		}
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity != null && playerEntity.data.doubleJump)
		{
			return false;
		}
		return true;
	}

	protected bool CheckCanDoubleJump()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return false;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity == null)
		{
			return false;
		}
		if (playerEntity.data.doubleJump)
		{
			return false;
		}
		if (entity.data.characterControlProperty.IsGrounded())
		{
			return false;
		}
		return true;
	}

	protected void DoJump()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: true);
	}
}
