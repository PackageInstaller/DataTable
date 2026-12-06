using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

public class DashWave : MonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private CenterWaveVolumeComponent GKCHLGIIJFN;

	private bool AAMDODADHEL;

	private float GANEAEFOHEO;

	public void OIOBICFOPDB(bool GINFEKABFFF)
	{
		if (GINFEKABFFF)
		{
			GKCHLGIIJFN.isActive.SetValue(new BoolParameter(value: true));
			GKCHLGIIJFN.CenterPos.SetValue(new Vector2Parameter(Camera.main.WorldToViewportPoint(transform.position)));
			AAMDODADHEL = true;
		}
		if (AAMDODADHEL)
		{
			if (GKCHLGIIJFN.MoveDistance.value < GKCHLGIIJFN.MaxMoveDistance.value)
			{
				GANEAEFOHEO += GKCHLGIIJFN.MoveSpeed.value * Time.deltaTime;
			}
			else
			{
				AAMDODADHEL = false;
				GANEAEFOHEO = 0f;
				GKCHLGIIJFN.isActive.SetValue(new BoolParameter(value: false));
			}
			GKCHLGIIJFN.MoveDistance.SetValue(new FloatParameter(GANEAEFOHEO));
		}
	}

	public void FLKHFKCODLD()
	{
		AAMDODADHEL = false;
		GANEAEFOHEO = 0f;
		if (GKCHLGIIJFN != null && GKCHLGIIJFN.MoveDistance != null)
		{
			GKCHLGIIJFN.MoveDistance.SetValue(new FloatParameter(0f));
		}
	}

	public void FKBEHNIDJED()
	{
		GKCHLGIIJFN.Dispose();
	}

	public DashWave()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Start()
	{
		NGIIIJKBPKB = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.volume;
		for (int i = 0; i < NGIIIJKBPKB.profile.components.Count; i++)
		{
			if (NGIIIJKBPKB.profile.components.get_Item(i).GetType() == typeof(CenterWaveVolumeComponent))
			{
				GKCHLGIIJFN = NGIIIJKBPKB.profile.components.get_Item(i) as CenterWaveVolumeComponent;
				GKCHLGIIJFN.isActive.SetValue(new BoolParameter(value: false));
			}
		}
	}
}
