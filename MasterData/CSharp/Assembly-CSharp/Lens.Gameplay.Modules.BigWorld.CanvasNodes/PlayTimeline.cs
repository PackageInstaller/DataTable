using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("播放Timeline")]
[Name("播放Timeline", 0)]
public class PlayTimeline : ActionTask
{
	private AssetOperation m_timelineHandle;

	private GameObject m_timelineObj;

	private ITimeline m_timeline;

	[Name("timeline路径", 0)]
	public BBParameter<string> timelinePath;

	private float time;

	protected override string info => "播放Timeline";

	protected override void OnExecute()
	{
		time = 0f;
		m_timelineHandle = AssetManager.Instance.LoadAssetSync<GameObject>(timelinePath.value, EAssetOperationModule.Battle);
		if (m_timelineHandle.Success)
		{
			GameObject gameObject = Object.Instantiate(m_timelineHandle.GetAsset<GameObject>());
			m_timeline = gameObject.GetComponent<TimelineControl>();
			if (m_timeline == null)
			{
				EndAction(success: false);
			}
		}
		else
		{
			EndAction(success: false);
			MJLog.LogError("timeline 播放异常 配置问题 {0}", timelinePath.value);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		time += TimeManager.globalDeltaTime;
		if (time < m_timeline.duration)
		{
			m_timeline.SetTime(time);
			return;
		}
		ExternalManager.Destroy(m_timelineObj);
		m_timelineHandle.Dispose();
		m_timelineHandle = default;
		EndAction(success: true);
	}
}
