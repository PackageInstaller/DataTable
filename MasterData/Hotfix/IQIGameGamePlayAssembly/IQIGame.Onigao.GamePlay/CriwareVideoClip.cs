using CriWare.CriTimeline.Mana;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class CriwareVideoClip : CriManaClip
{
	[SerializeField]
	public string videoPath;

	[SerializeField]
	public AnimationCurve alpha;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		UnitView unitViewByEntityDriver = BattleClientUtil.GetUnitViewByEntityDriver(owner.GetComponent<EntityDriver>());
		string moviePath = string.Empty;
		if (unitViewByEntityDriver != null)
		{
			moviePath = FrameworkPath.GetVideoFilePath(PathConstant.GetUnitVideoPath(unitViewByEntityDriver.roleName, videoPath));
		}
		m_moviePath = moviePath;
		return ScriptPlayable<CriwareVideoBehaviour>.Create(graph);
	}
}
