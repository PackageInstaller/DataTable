using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class En_Controller : MonoBehaviour
{
	public struct CPECODOKLKN(float FDNNDMIBFEN, float GEMFDICKGIG, float ENDCMANJNKK, float IFOLFMMCCKO, Vector2 ACCPPFCJFKG)
	{
		public readonly Vector2 GKAJGGPDEPI = new Vector2(FDNNDMIBFEN, GEMFDICKGIG);

		public readonly Vector2 CIHOBLAFLGL = new Vector2(ENDCMANJNKK, IFOLFMMCCKO);

		public readonly Vector2 JBAADMBMJJE = ACCPPFCJFKG;
	}

	[CompilerGenerated]
	private sealed class JKIODFNACBG
	{
		public CPECODOKLKN range;

		public En_Controller _003C_003E4__this;

		public JKIODFNACBG()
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

		internal bool MKGGKFCHAMF(Vector2 point)
		{
			return Physics2D.Raycast(point, range.JBAADMBMJJE, _003C_003E4__this._detectionRayLength, _003C_003E4__this._groundLayer);
		}
	}

	[SerializeField]
	private float _currentVerticalSpeed;

	private bool APIGPEMABDD;

	private Vector3 LLOBKOGNKEN;

	[Header("COLLISION")]
	[SerializeField]
	private Bounds _characterBounds;

	[SerializeField]
	private LayerMask _groundLayer;

	[SerializeField]
	private int _detectorCount = 3;

	[SerializeField]
	private float _detectionRayLength = 0.1f;

	[SerializeField]
	[Range(0.1f, 0.3f)]
	private float _rayBuffer = 0.1f;

	private CPECODOKLKN HECKJJDEIJD;

	private CPECODOKLKN EGDMHDPHBNA;

	private CPECODOKLKN PHBOFIFBGBK;

	private CPECODOKLKN NFKKIAEDDIJ;

	[SerializeField]
	private bool _colUp;

	[SerializeField]
	private bool _colRight;

	[SerializeField]
	private bool _colDown;

	[SerializeField]
	private bool _colLeft;

	[SerializeField]
	[Header("GRAVITY")]
	private float _fallClamp = -40f;

	[SerializeField]
	private float _fallClampReverse = 40f;

	private float GGACPJFEOBM;

	private void PCELEMPDEKD()
	{
		CPPKHIDOCIP();
		bool colDown = APLKEBDMNNK(PHBOFIFBGBK);
		APLKEBDMNNK(HECKJJDEIJD);
		_colDown = colDown;
		_colUp = APLKEBDMNNK(HECKJJDEIJD);
		_colLeft = APLKEBDMNNK(NFKKIAEDDIJ);
		_colRight = APLKEBDMNNK(EGDMHDPHBNA);
	}

	private void Update()
	{
		if (APIGPEMABDD)
		{
			PCELEMPDEKD();
			DJONKLOIGPD();
			PFLAILEGOKN();
		}
	}

	private void Awake()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((float[])/*Error near IL_0004: Stack underflow*/)[checked((nint)/*Error near IL_0003: Stack underflow*/)];
		/*Error near IL_0004: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(transform.position + _characterBounds.center, _characterBounds.size);
		if (Application.isPlaying)
		{
			return;
		}
		CPPKHIDOCIP();
		Gizmos.color = Color.blue;
		foreach (CPECODOKLKN item in new List<CPECODOKLKN> { HECKJJDEIJD, EGDMHDPHBNA, PHBOFIFBGBK, NFKKIAEDDIJ })
		{
			foreach (Vector2 item2 in GGLGFDIHMAF(item))
			{
				Gizmos.DrawRay(item2, item.JBAADMBMJJE * _detectionRayLength);
			}
		}
	}

	private void PFLAILEGOKN()
	{
		Vector3 position = transform.position;
		LLOBKOGNKEN = new Vector3(0f, _currentVerticalSpeed);
		Vector3 vector = LLOBKOGNKEN * Time.deltaTime;
		if (!Physics2D.OverlapBox(position + vector, _characterBounds.size, 0f, _groundLayer))
		{
			transform.position += vector;
		}
	}

	private IEnumerable<Vector2> GGLGFDIHMAF(CPECODOKLKN FMDDONDECMJ)
	{
		for (int i = 0; i < _detectorCount; i++)
		{
			float t = (float)i / (float)(_detectorCount - 1);
			yield return Vector2.Lerp(FMDDONDECMJ.GKAJGGPDEPI, FMDDONDECMJ.CIHOBLAFLGL, t);
		}
	}

	private void GPIJEPMACPH()
	{
		APIGPEMABDD = true;
	}

	private void CPPKHIDOCIP()
	{
		Bounds bounds = new Bounds(transform.position, _characterBounds.size);
		PHBOFIFBGBK = new CPECODOKLKN(bounds.min.x + _rayBuffer, bounds.min.y, bounds.max.x - _rayBuffer, bounds.min.y, Vector2.down);
		HECKJJDEIJD = new CPECODOKLKN(bounds.min.x + _rayBuffer, bounds.max.y, bounds.max.x - _rayBuffer, bounds.max.y, Vector2.up);
		NFKKIAEDDIJ = new CPECODOKLKN(bounds.min.x, bounds.min.y + _rayBuffer, bounds.min.x, bounds.max.y - _rayBuffer, Vector2.left);
		EGDMHDPHBNA = new CPECODOKLKN(bounds.max.x, bounds.min.y + _rayBuffer, bounds.max.x, bounds.max.y - _rayBuffer, Vector2.right);
	}

	private void DJONKLOIGPD()
	{
		if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
		{
			if (_colDown)
			{
				if (_currentVerticalSpeed < 0f)
				{
					_currentVerticalSpeed = 0f;
				}
				return;
			}
			GGACPJFEOBM = 30f;
			_currentVerticalSpeed -= GGACPJFEOBM * Time.deltaTime;
			if (_currentVerticalSpeed < _fallClamp)
			{
				_currentVerticalSpeed = _fallClamp;
			}
		}
		else if (_colUp)
		{
			if (_currentVerticalSpeed > 0f)
			{
				_currentVerticalSpeed = 0f;
			}
		}
		else
		{
			GGACPJFEOBM = 30f;
			_currentVerticalSpeed += GGACPJFEOBM * Time.deltaTime;
			if (_currentVerticalSpeed > _fallClampReverse)
			{
				_currentVerticalSpeed = _fallClampReverse;
			}
		}
	}

	[CompilerGenerated]
	private bool APLKEBDMNNK(CPECODOKLKN FMDDONDECMJ)
	{
		JKIODFNACBG CS_0024_003C_003E8__locals6 = new JKIODFNACBG();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.range = FMDDONDECMJ;
		return GGLGFDIHMAF(CS_0024_003C_003E8__locals6.range).Any((Vector2 point) => Physics2D.Raycast(point, CS_0024_003C_003E8__locals6.range.JBAADMBMJJE, CS_0024_003C_003E8__locals6._003C_003E4__this._detectionRayLength, CS_0024_003C_003E8__locals6._003C_003E4__this._groundLayer));
	}
}
