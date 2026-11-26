using UnityEngine;

namespace Lens.Framework.Managers;

public class SetTargetFrameRateController : BaseFrameRateController
{
	private WaitForSeconds m_LongWait;

	private WaitForSeconds m_ShortWait;

	public SetTargetFrameRateController()
	{
		m_LongWait = new WaitForSeconds(10f);
		m_ShortWait = new WaitForSeconds(0.1f);
	}

	protected override void OnEnable()
	{
	}

	protected override void OnDisable()
	{
	}

	protected override void OnTargetFrameRateChange()
	{
		Application.targetFrameRate = TargetFrameRate;
	}
}
