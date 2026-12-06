using CommonFrameWork;
using UnityEngine;

public class SubStageCameraConfig : MonoBehaviour
{
	public CustomizeCameraParam config;

	private Camera ALAMNKFELDE;

	private void NKDOPIHEGNE()
	{
		if (!Application.isBatchMode)
		{
			if (ALAMNKFELDE == null)
			{
				GameObject gameObject = new GameObject("__TempCamera__");
				ALAMNKFELDE = gameObject.AddComponent<Camera>();
				gameObject.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
			}
			ALAMNKFELDE.transform.position = config.Position;
			ALAMNKFELDE.transform.rotation = Quaternion.Euler(config.AngleX, config.AngleY, 0f);
			ALAMNKFELDE.fieldOfView = 40f;
		}
	}

	private void EOMGJFCODJA()
	{
		if (ALAMNKFELDE != null)
		{
			config.Position = ALAMNKFELDE.transform.position;
			return;
		}
		Camera main = Camera.main;
		if (main != null)
		{
			config.Position = main.transform.position;
		}
	}

	public SubStageCameraConfig()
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

	private void OnDrawGizmosSelected()
	{
		Vector3 center = new Vector3((config.StageRange.x + config.StageRange.y) * 0.5f, 0.1f, (config.StageRange.z + config.StageRange.w) * 0.5f);
		Vector3 size = new Vector3(config.StageRange.y - config.StageRange.x, 0f, config.StageRange.w - config.StageRange.z);
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(center, size);
		if (NKKIJGDCLGA.NKAPEHMHMDB != null)
		{
			JEDDCELOEPH gPHBAOJFLEJ = LJNOABFALEH.GPHBAOJFLEJ;
			if (gPHBAOJFLEJ != null && gPHBAOJFLEJ.DGHAPLOIMPJ != null && gPHBAOJFLEJ.DGHAPLOIMPJ.PGMDKDCJLPH != null)
			{
				Gizmos.DrawLine(NKKIJGDCLGA.NKAPEHMHMDB.transform.position, gPHBAOJFLEJ.DGHAPLOIMPJ.PGMDKDCJLPH.IEELGIJIDAL);
			}
			else if (MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB != null)
			{
				Gizmos.DrawLine(NKKIJGDCLGA.NKAPEHMHMDB.transform.position, MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.KKGEHCPMFDC);
			}
		}
		Gizmos.color = Color.white;
	}

	private void OnValidate()
	{
		if (!Application.isPlaying)
		{
			NKDOPIHEGNE();
		}
		else if (MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB != null)
		{
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.HJJBLEHPIIF(config);
		}
		else
		{
			LJNOABFALEH.GPHBAOJFLEJ?.HJJBLEHPIIF(config);
		}
	}
}
