using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PuzzleAdvClue : UIBaseData
{
	public int cid;

	public UniTaskCompletionSource tcs;

	public static UD_PuzzleAdvClue Create(UniTaskCompletionSource source)
	{
		UD_PuzzleAdvClue uD_PuzzleAdvClue = ClassPool.Get<UD_PuzzleAdvClue>();
		uD_PuzzleAdvClue.tcs = source;
		return uD_PuzzleAdvClue;
	}

	public override void OnPoolReset()
	{
		cid = 0;
		if (tcs != null)
		{
			UniTaskCompletionSource uniTaskCompletionSource = tcs;
			tcs = null;
			uniTaskCompletionSource.TrySetCanceled();
		}
	}
}
