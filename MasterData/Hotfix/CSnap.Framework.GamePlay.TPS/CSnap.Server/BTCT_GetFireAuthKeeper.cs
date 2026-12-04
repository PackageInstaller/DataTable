using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("尝试加入开火人数", 0)]
[Category("行为树/状态保持")]
[Description("尝试获取开火权，并在离开节点作用域的时候返回开火权")]
public class BTCT_GetFireAuthKeeper : BTCT_StateKeeper
{
	private bool _hasFireAuth;

	protected override bool OnCheck()
	{
		return _hasFireAuth;
	}

	protected override void OnEnable()
	{
		_hasFireAuth = false;
		base.OnEnable();
	}

	public override void ChangeState()
	{
		AIDispatchComponent component = Context.EntityActor.OwnerEntity.GetComponent<AIDispatchComponent>();
		if (component == null)
		{
			_hasFireAuth = true;
		}
		else if (AIDispatchUtility.RequestFire(Context.AttachedEntityWorld, component.DispatchRole))
		{
			_hasFireAuth = true;
		}
	}

	public override void RecoverState()
	{
		if (_hasFireAuth)
		{
			AIDispatchComponent component = Context.EntityActor.OwnerEntity.GetComponent<AIDispatchComponent>();
			if (component != null)
			{
				AIDispatchUtility.ReleaseFire(Context.AttachedEntityWorld, component.DispatchRole);
			}
		}
	}
}
