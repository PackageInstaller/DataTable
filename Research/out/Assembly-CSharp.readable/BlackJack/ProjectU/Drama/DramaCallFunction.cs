using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Drama;

public class DramaCallFunction : DramaBase
{
	private string m_param;

	private Action<Dictionary<string, object>> mAct;

	public string Param => m_param;

	public override bool ParseData()
	{
		TryGet("param", ref m_param);
		return base.ParseData();
	}

	public void SetAction(Action<Dictionary<string, object>> p1)
	{
		mAct = p1;
	}

	protected override void OnStart()
	{
		if (mAct != null)
		{
			mAct(GetCtx());
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		mbCheckEnd = true;
		base.OnTick(p1);
	}
}
