using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class PuzzleAdvFactory
{
	public static PuzzleAdvParts CreateParts(int cid, PuzzleAdvContext context)
	{
		PuzzleAdvParts puzzleAdvParts = ((EPuzzle2DPartsType)TableCenter.puzzleAdvParts.Get(cid).Type) switch
		{
			EPuzzle2DPartsType.Survey => ClassPool<PuzzleAdvParts_Survey>.Get(), 
			EPuzzle2DPartsType.Talk => ClassPool<PuzzleAdvParts_Talk>.Get(), 
			EPuzzle2DPartsType.Submit => ClassPool<PuzzleAdvParts_Submit>.Get(), 
			EPuzzle2DPartsType.Door => ClassPool<PuzzleAdvParts_Door>.Get(), 
			EPuzzle2DPartsType.Trigger => ClassPool<PuzzleAdvParts_Trigger>.Get(), 
			_ => ClassPool<PuzzleAdvParts>.Get(), 
		};
		puzzleAdvParts.Initialize(context, cid);
		return puzzleAdvParts;
	}
}
