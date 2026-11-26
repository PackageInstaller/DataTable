using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageCountCloudOptions : UIModuleOptions, ICountCloud
{
	private ICountCloud m_countCloud;

	public void InitPageCountCloud(ICountCloud countCloud)
	{
		m_countCloud = countCloud;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_countCloud = null;
	}

	public void Start(int maxWave, float totalDuration, Action onClose, Action onRestart = null)
	{
		m_countCloud.Start(maxWave, totalDuration, onClose, onRestart);
	}

	public void SetTravelElapsedDuration(float elapsedDuration)
	{
		m_countCloud?.SetTravelElapsedDuration(elapsedDuration);
	}

	public void SetWave(int wave)
	{
		m_countCloud.SetWave(wave);
	}

	public void ExecMark(int entityId, bool success)
	{
		m_countCloud.ExecMark(entityId, success);
	}

	public void ClearMark()
	{
		m_countCloud.ClearMark();
	}

	public void StartSettle(Action onComplete)
	{
		m_countCloud?.StartSettle(onComplete);
	}

	public void ExecSettleMark(int entityId)
	{
		m_countCloud.ExecSettleMark(entityId);
	}

	public void FinishSettle()
	{
		m_countCloud.FinishSettle();
	}

	public void Reset()
	{
		m_countCloud.Reset();
	}
}
