using System;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayPostprocessCtrl : TRenderPostprocessController
{
	public LevelPlayRegionController regionCtrl => parent as LevelPlayRegionController;

	public override Action<Func<UniTask>> AddPreloadAfterScene => regionCtrl.sceneCtrl.AddPreloadAfterScene;
}
