using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Env_Manager : MonoBehaviour
{
	public struct MGFJNEHMMHB(float FDNNDMIBFEN, float GEMFDICKGIG, float ENDCMANJNKK, float IFOLFMMCCKO, Vector2 ACCPPFCJFKG)
	{
		public readonly Vector2 GKAJGGPDEPI = new Vector2(FDNNDMIBFEN, GEMFDICKGIG);

		public readonly Vector2 CIHOBLAFLGL = new Vector2(ENDCMANJNKK, IFOLFMMCCKO);

		public readonly Vector2 JBAADMBMJJE = ACCPPFCJFKG;
	}

	[CompilerGenerated]
	private sealed class HDJELCMAAKN
	{
		public MGFJNEHMMHB range;

		public Env_Manager _003C_003E4__this;

		internal bool MKGGKFCHAMF(Vector2 point)
		{
			return Physics2D.Raycast(point, range.JBAADMBMJJE, _003C_003E4__this._detectionRayLength, _003C_003E4__this._otherLayer);
		}

		public HDJELCMAAKN()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool APIGPEMABDD;

	public float _currentHorizontalSpeed;

	public float _currentVerticalSpeed;

	[Header("COLLISION")]
	[SerializeField]
	private Bounds _characterBounds;

	[SerializeField]
	protected LayerMask _otherLayer;

	[SerializeField]
	private int _detectorCount = 3;

	[SerializeField]
	private float _detectionRayLength = 0.1f;

	[Range(0.1f, 0.3f)]
	[SerializeField]
	private float _rayBuffer = 0.1f;

	private MGFJNEHMMHB HECKJJDEIJD;

	private MGFJNEHMMHB EGDMHDPHBNA;

	private MGFJNEHMMHB PHBOFIFBGBK;

	private MGFJNEHMMHB NFKKIAEDDIJ;

	[SerializeField]
	public bool _colUp_other;

	[SerializeField]
	public bool _colRight_other;

	[SerializeField]
	public bool _colDown_other;

	[SerializeField]
	public bool _colLeft_other;

	private float MLOHNFBEKPF;

	public virtual void Update()
	{
		if (APIGPEMABDD)
		{
			PCELEMPDEKD();
		}
	}

	private void GPIJEPMACPH()
	{
		APIGPEMABDD = true;
	}

	public virtual void Awake()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((float[])/*Error near IL_0004: Stack underflow*/)[checked((nint)/*Error near IL_0003: Stack underflow*/)];
		/*Error near IL_0004: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void PCELEMPDEKD()
	{
		CPPKHIDOCIP();
		_colDown_other = GNONIBLDADJ(PHBOFIFBGBK);
		_colUp_other = GNONIBLDADJ(HECKJJDEIJD);
		_colLeft_other = GNONIBLDADJ(NFKKIAEDDIJ);
		_colRight_other = GNONIBLDADJ(EGDMHDPHBNA);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(transform.position + _characterBounds.center, _characterBounds.size);
		if (!Application.isPlaying)
		{
			CPPKHIDOCIP();
			Gizmos.color = Color.blue;
			foreach (MGFJNEHMMHB item in new List<MGFJNEHMMHB> { HECKJJDEIJD, EGDMHDPHBNA, PHBOFIFBGBK, NFKKIAEDDIJ })
			{
				foreach (Vector2 item2 in GGLGFDIHMAF(item))
				{
					Gizmos.DrawRay(item2, item.JBAADMBMJJE * _detectionRayLength);
				}
			}
		}
		if (Application.isPlaying)
		{
			Gizmos.color = Color.red;
			Vector3 vector = new Vector3(_currentHorizontalSpeed, _currentVerticalSpeed) * Time.deltaTime;
			Gizmos.DrawWireCube(transform.position + vector, _characterBounds.size);
		}
	}

	private void CPPKHIDOCIP()
	{
		Bounds bounds = new Bounds(transform.position, _characterBounds.size);
		PHBOFIFBGBK = new MGFJNEHMMHB(bounds.min.x + _rayBuffer, bounds.min.y, bounds.max.x - _rayBuffer, bounds.min.y, Vector2.down);
		HECKJJDEIJD = new MGFJNEHMMHB(bounds.min.x + _rayBuffer, bounds.max.y, bounds.max.x - _rayBuffer, bounds.max.y, Vector2.up);
		NFKKIAEDDIJ = new MGFJNEHMMHB(bounds.min.x, bounds.min.y + _rayBuffer, bounds.min.x, bounds.max.y - _rayBuffer, Vector2.left);
		EGDMHDPHBNA = new MGFJNEHMMHB(bounds.max.x, bounds.min.y + _rayBuffer, bounds.max.x, bounds.max.y - _rayBuffer, Vector2.right);
	}

	private IEnumerable<Vector2> GGLGFDIHMAF(MGFJNEHMMHB FMDDONDECMJ)
	{
		for (int i = 0; i < _detectorCount; i++)
		{
			float t = (float)i / (float)(_detectorCount - 1);
			yield return Vector2.Lerp(FMDDONDECMJ.GKAJGGPDEPI, FMDDONDECMJ.CIHOBLAFLGL, t);
		}
	}

	[CompilerGenerated]
	private bool GNONIBLDADJ(MGFJNEHMMHB FMDDONDECMJ)
	{
		HDJELCMAAKN CS_0024_003C_003E8__locals6 = new HDJELCMAAKN();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.range = FMDDONDECMJ;
		return GGLGFDIHMAF(CS_0024_003C_003E8__locals6.range).Any((Vector2 point) => Physics2D.Raycast(point, CS_0024_003C_003E8__locals6.range.JBAADMBMJJE, CS_0024_003C_003E8__locals6._003C_003E4__this._detectionRayLength, CS_0024_003C_003E8__locals6._003C_003E4__this._otherLayer));
	}
}
