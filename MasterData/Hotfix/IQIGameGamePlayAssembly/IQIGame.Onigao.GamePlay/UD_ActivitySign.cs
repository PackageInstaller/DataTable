using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_ActivitySign : UIBaseData
{
	public AutoResetUniTaskCompletionSource taskOpenSignInSource { get; set; }

	public UD_ActivitySign Sync(AutoResetUniTaskCompletionSource taskSource)
	{
		taskOpenSignInSource = taskSource;
		return this;
	}

	private void Clear()
	{
		taskOpenSignInSource = null;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_ActivitySign NewFromPool()
	{
		return ClassPool<UD_ActivitySign>.Get();
	}
}
