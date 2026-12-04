using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class ExtendExSignalEmitter : ExSignalEmitter
{
	[SerializeField]
	public List<ExSignalEmitterData> signals = new List<ExSignalEmitterData>();
}
