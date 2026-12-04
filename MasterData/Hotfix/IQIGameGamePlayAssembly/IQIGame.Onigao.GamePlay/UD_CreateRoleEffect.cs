using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_CreateRoleEffect : UIBaseData
{
	public AutoResetUniTaskCompletionSource taskCompletionSource { get; set; }

	public UD_CreateRoleEffect Sync(AutoResetUniTaskCompletionSource taskSource)
	{
		taskCompletionSource = taskSource;
		return this;
	}

	private void Clear()
	{
		taskCompletionSource = null;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_CreateRoleEffect NewFromPool()
	{
		return ClassPool<UD_CreateRoleEffect>.Get();
	}
}
