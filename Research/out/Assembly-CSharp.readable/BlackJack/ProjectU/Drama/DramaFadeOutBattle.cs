using System;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaFadeOutBattle : DramaBase
{
	public Color color;

	public Action<Color> EventOnFade;

	public override bool ParseData()
	{
		bool result = TryGet("color", ref color);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		EventOnFade?.Invoke(color);
		mbCheckEnd = true;
	}
}
