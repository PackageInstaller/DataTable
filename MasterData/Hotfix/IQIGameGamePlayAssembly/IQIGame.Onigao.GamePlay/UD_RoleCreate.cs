using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_RoleCreate : UIBaseData
{
	public AutoResetUniTaskCompletionSource taskRoleCreateSource { get; set; }

	public UD_RoleCreate Sync(AutoResetUniTaskCompletionSource taskSource)
	{
		taskRoleCreateSource = taskSource;
		return this;
	}

	private void Clear()
	{
		taskRoleCreateSource = null;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_RoleCreate NewFromPool()
	{
		return ClassPool<UD_RoleCreate>.Get();
	}
}
