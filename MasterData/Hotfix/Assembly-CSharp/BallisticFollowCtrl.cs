using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;

public class BallisticFollowCtrl : MonoBehaviour
{
	public enum GCMDEEPKNPO
	{
		Always,
		OutsideTargetRange,
		StrategyType
	}

	public GCMDEEPKNPO followType;

	public bool staticFollowType;

	[Header("表演模式用属性")]
	public float range = 10f;

	public float xOffset = 2f;

	public float yOffset = 1.5f;

	public float zOffset = -3.4f;

	public float PerformanceCameraDamping;

	public bool alwaysfollow;

	[Header("战略模式用属性")]
	public float CameraDiastnce;

	public float StrategyCameraDamping;

	[Header("通用属性")]
	public float minDistance = 1f;

	public float blendstime;

	private Transform JKLMLNPNGKI;

	[CompilerGenerated]
	private int EOJODNMDEAK__BackingField;

	private CinemachineVirtualCamera AIMBMNHBDAE;

	[CompilerGenerated]
	private float FEBAOEHJMPC__BackingField;

	[CompilerGenerated]
	private float LKPOJCLEJJD__BackingField;

	private int JMFOIENFPFJ;

	private float INBJPBLKNNJ;

	private bool LADOHJBGIPL;

	public Vector3 IEELGIJIDAL
	{
		get
		{
			return PHNHENOECNH.position;
		}
		set
		{
			PHNHENOECNH.position = value;
		}
	}

	public Transform PAHPBBBPIBC
	{
		get
		{
			return AIMBMNHBDAE.Follow;
		}
		set
		{
			AIMBMNHBDAE.Follow = value;
		}
	}

	private Transform PHNHENOECNH
	{
		get
		{
			if (JKLMLNPNGKI == null)
			{
				GameObject gameObject = new GameObject("BallisticFollowTarget");
				JKLMLNPNGKI = gameObject.transform;
			}
			return JKLMLNPNGKI;
		}
	}

	public int KDLOGDNAJHF
	{
		[CompilerGenerated]
		get
		{
			return EOJODNMDEAK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EOJODNMDEAK__BackingField = value;
		}
	}

	public float BHFKELOEHIO
	{
		[CompilerGenerated]
		get
		{
			return FEBAOEHJMPC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FEBAOEHJMPC__BackingField = value;
		}
	}

	public float AEMPADPKKNB
	{
		[CompilerGenerated]
		get
		{
			return LKPOJCLEJJD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LKPOJCLEJJD__BackingField = value;
		}
	}
}
