using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public static class PlayableModuleFactory
{
	public delegate IPlayableModule ProducePlayableModule();

	public static readonly Dictionary<EPlayableType, Type> PlayableTypeModuleDic = new Dictionary<EPlayableType, Type> { 
	{
		EPlayableType.WumiOneTouchDraw,
		typeof(WumiOneTouchDraw)
	} };

	public static readonly Dictionary<EPlayableType, ProducePlayableModule> TypeModuleProduceFuncDic = new Dictionary<EPlayableType, ProducePlayableModule> { 
	{
		EPlayableType.WumiOneTouchDraw,
		ProduceWumiOneTouchDraw
	} };

	public static WumiOneTouchDraw ProduceWumiOneTouchDraw()
	{
		return ClassManager.Get<WumiOneTouchDraw>();
	}
}
