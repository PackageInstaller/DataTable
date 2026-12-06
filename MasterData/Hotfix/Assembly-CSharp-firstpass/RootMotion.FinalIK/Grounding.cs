using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class Grounding
{
	[Serializable]
	public enum Quality
	{
		Fastest,
		Simple,
		Best
	}

	public class NILMCKJFJDD
	{
		[CompilerGenerated]
		private bool MBIJCGHDEFJ__BackingField;

		[CompilerGenerated]
		private Vector3 ADNJMIGEOBK__BackingField;

		public Quaternion CFAMCHLGEMI = Quaternion.identity;

		[CompilerGenerated]
		private bool NCDLAPELBFD__BackingField;

		[CompilerGenerated]
		private float NKGKFFCDLNC__BackingField;

		[CompilerGenerated]
		private Vector3 GGGMAGCFONK__BackingField;

		[CompilerGenerated]
		private Transform NGKABJHKDNB__BackingField;

		[CompilerGenerated]
		private float GOPOANGLPDA__BackingField;

		public bool IIMOLGOHLBB;

		[CompilerGenerated]
		private RaycastHit GNHDPKOKOMH__BackingField;

		[CompilerGenerated]
		private RaycastHit IAEHMNDDOEF__BackingField;

		private Grounding IPBENELHGHG;

		private float BILAIJGNGMJ;

		private float PHLIBECGKMO;

		private Vector3 HOIOOMJHBJL;

		private Quaternion JDCKAIOPEKK;

		private Quaternion JEOBKKJDPFE;

		private Vector3 PDOJHIHOJKC = Vector3.up;

		private bool LPIMDJODFJM;

		private Vector3 EICOMMHLCJL;

		private Vector3 DPADODCKOMF;

		private int JFDBEBMJNEE;

		public bool PKBIBPOKJEJ
		{
			[CompilerGenerated]
			get
			{
				return MBIJCGHDEFJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MBIJCGHDEFJ__BackingField = value;
			}
		}

		public Vector3 PICDOLGCDAO
		{
			[CompilerGenerated]
			get
			{
				return ADNJMIGEOBK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ADNJMIGEOBK__BackingField = value;
			}
		}

		public bool JOHCLJKEGLP
		{
			[CompilerGenerated]
			get
			{
				return NCDLAPELBFD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NCDLAPELBFD__BackingField = value;
			}
		}

		public float JLMMALJOADH
		{
			[CompilerGenerated]
			get
			{
				return NKGKFFCDLNC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NKGKFFCDLNC__BackingField = value;
			}
		}

		public Vector3 BIMLBBMNGDF
		{
			[CompilerGenerated]
			get
			{
				return GGGMAGCFONK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GGGMAGCFONK__BackingField = value;
			}
		}

		public Transform PPJGFEAOAKE
		{
			[CompilerGenerated]
			get
			{
				return NGKABJHKDNB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NGKABJHKDNB__BackingField = value;
			}
		}

		public float PMPPKDHLAPD
		{
			[CompilerGenerated]
			get
			{
				return GOPOANGLPDA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GOPOANGLPDA__BackingField = value;
			}
		}

		public RaycastHit DEDBJHGPIKJ
		{
			[CompilerGenerated]
			get
			{
				return GNHDPKOKOMH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GNHDPKOKOMH__BackingField = value;
			}
		}

		public RaycastHit NCGDCGMLBBK
		{
			[CompilerGenerated]
			get
			{
				return IAEHMNDDOEF__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IAEHMNDDOEF__BackingField = value;
			}
		}

		public RaycastHit AKAFGKCGJBK
		{
			get
			{
				if (IPBENELHGHG.quality == Quality.Best)
				{
					return NCGDCGMLBBK;
				}
				return DEDBJHGPIKJ;
			}
		}

		public float HOJCEDLCLAF => Mathf.Clamp(JLMMALJOADH, 0f - IPBENELHGHG.maxStep, IPBENELHGHG.maxStep);

		private float PHFLLMGGNKH => IPBENELHGHG.MBNBHMPLEOG(DPADODCKOMF, IPBENELHGHG.root.position - PDOJHIHOJKC * IPBENELHGHG.heightOffset);

		public void GGMBBFPLMHH()
		{
			HOIOOMJHBJL = PPJGFEAOAKE.position;
			BILAIJGNGMJ = Time.deltaTime;
			PMPPKDHLAPD = 0f;
			PICDOLGCDAO = PPJGFEAOAKE.position;
			CFAMCHLGEMI = Quaternion.identity;
		}

		private void DMCJBIAEILK(Vector3 NEJOGHFLELD, Vector3 FLCHFMLAKHE, Vector3 PMMLNHLOOJH)
		{
			NEJOGHFLELD = AEMIOMDJBCA(NEJOGHFLELD);
			JDCKAIOPEKK = Quaternion.FromToRotation(PDOJHIHOJKC, NEJOGHFLELD);
			Vector3 cDDENBGIPKG = GABLKEBLHNF.BHKODBFJIGC(DPADODCKOMF + PDOJHIHOJKC * IPBENELHGHG.maxStep, -PDOJHIHOJKC, NEJOGHFLELD, FLCHFMLAKHE);
			JLMMALJOADH = LGCANNDHJIP(cDDENBGIPKG);
			float max = LGCANNDHJIP(PMMLNHLOOJH);
			JLMMALJOADH = Mathf.Clamp(JLMMALJOADH, float.NegativeInfinity, max);
		}

		private float LGCANNDHJIP(Vector3 CDDENBGIPKG)
		{
			return IPBENELHGHG.MBNBHMPLEOG(DPADODCKOMF, CDDENBGIPKG) - PHFLLMGGNKH;
		}

		public void DIJEBFFMCGA(Grounding IPBENELHGHG, Transform PPJGFEAOAKE, int JFDBEBMJNEE)
		{
			JOHCLJKEGLP = false;
			this.IPBENELHGHG = IPBENELHGHG;
			this.PPJGFEAOAKE = PPJGFEAOAKE;
			this.JFDBEBMJNEE = JFDBEBMJNEE;
			PDOJHIHOJKC = Vector3.up;
			PICDOLGCDAO = PPJGFEAOAKE.position;
			CFAMCHLGEMI = Quaternion.identity;
			JOHCLJKEGLP = true;
			KEINKKPOJNL();
		}

		private Quaternion GBLKHGDCMOI()
		{
			if (IPBENELHGHG.maxFootRotationAngle <= 0f)
			{
				return Quaternion.identity;
			}
			if (IPBENELHGHG.maxFootRotationAngle >= 180f)
			{
				return JDCKAIOPEKK;
			}
			return Quaternion.RotateTowards(Quaternion.identity, JDCKAIOPEKK, IPBENELHGHG.maxFootRotationAngle);
		}

		private RaycastHit AEHNEJLNLPB(Vector3 OKKIIMPFCFJ)
		{
			RaycastHit hitInfo = default;
			Vector3 vector = IPBENELHGHG.FGCANNKCBCM();
			if (IIMOLGOHLBB)
			{
				vector = -vector;
			}
			Vector3 vector2 = DPADODCKOMF + vector;
			if (IPBENELHGHG.overstepFallsDown)
			{
				hitInfo.point = vector2 - PDOJHIHOJKC * IPBENELHGHG.maxStep;
			}
			else
			{
				hitInfo.point = new Vector3(vector2.x, IPBENELHGHG.root.position.y, vector2.z);
			}
			hitInfo.normal = PDOJHIHOJKC;
			Vector3 vector3 = vector2 + IPBENELHGHG.maxStep * PDOJHIHOJKC;
			Vector3 point = vector3 + OKKIIMPFCFJ;
			if (Physics.CapsuleCast(vector3, point, IPBENELHGHG.footRadius, -PDOJHIHOJKC, out hitInfo, IPBENELHGHG.maxStep * 2f, IPBENELHGHG.layers, QueryTriggerInteraction.Ignore) && float.IsNaN(hitInfo.point.x))
			{
				hitInfo.point = vector2 - PDOJHIHOJKC * IPBENELHGHG.maxStep * 2f;
				hitInfo.normal = PDOJHIHOJKC;
			}
			if (hitInfo.point == Vector3.zero && hitInfo.normal == Vector3.zero)
			{
				if (IPBENELHGHG.overstepFallsDown)
				{
					hitInfo.point = vector2 - PDOJHIHOJKC * IPBENELHGHG.maxStep;
				}
				else
				{
					hitInfo.point = new Vector3(vector2.x, IPBENELHGHG.root.position.y, vector2.z);
				}
			}
			return hitInfo;
		}

		public void PJLCCAHMMAP(Vector3 OPADFCOKLIM)
		{
			LPIMDJODFJM = true;
			EICOMMHLCJL = OPADFCOKLIM;
		}

		private void BPKJEJIOELG(Vector3 EDMLKCMJGCP, Vector3 PLBJLNMMDCI)
		{
			JDCKAIOPEKK = Quaternion.FromToRotation(PDOJHIHOJKC, AEMIOMDJBCA(EDMLKCMJGCP));
			JLMMALJOADH = LGCANNDHJIP(PLBJLNMMDCI);
		}

		private RaycastHit JEJGLPCEMHK(Vector3 OKKIIMPFCFJ)
		{
			RaycastHit hitInfo = default;
			Vector3 vector = DPADODCKOMF + OKKIIMPFCFJ;
			if (IPBENELHGHG.overstepFallsDown)
			{
				hitInfo.point = vector - PDOJHIHOJKC * IPBENELHGHG.maxStep;
			}
			else
			{
				hitInfo.point = new Vector3(vector.x, IPBENELHGHG.root.position.y, vector.z);
			}
			hitInfo.normal = PDOJHIHOJKC;
			if (IPBENELHGHG.maxStep <= 0f)
			{
				return hitInfo;
			}
			if (!IPBENELHGHG.isLegBox)
			{
				Physics.Raycast(vector + IPBENELHGHG.maxStep * PDOJHIHOJKC, -PDOJHIHOJKC, out hitInfo, IPBENELHGHG.maxStep * 2f, IPBENELHGHG.layers, QueryTriggerInteraction.Ignore);
			}
			else
			{
				RaycastHit[] array = Physics.BoxCastAll(PPJGFEAOAKE.TransformPoint(IPBENELHGHG.JNFHLFEBAHG(JFDBEBMJNEE)) + IPBENELHGHG.maxStep * PDOJHIHOJKC, IPBENELHGHG.JHPNAMCAJOM(JFDBEBMJNEE) * 0.5f, -PDOJHIHOJKC, PPJGFEAOAKE.rotation, IPBENELHGHG.maxStep * 2f, IPBENELHGHG.layers, QueryTriggerInteraction.Ignore);
				if (array.Length != 0)
				{
					hitInfo = array[0];
					RaycastHit[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						RaycastHit raycastHit = array2[i];
						if (raycastHit.point.y > hitInfo.point.y)
						{
							hitInfo = raycastHit;
						}
					}
				}
			}
			if (hitInfo.point == Vector3.zero && hitInfo.normal == Vector3.zero)
			{
				if (IPBENELHGHG.overstepFallsDown)
				{
					hitInfo.point = vector - PDOJHIHOJKC * IPBENELHGHG.maxStep;
				}
				else
				{
					hitInfo.point = new Vector3(vector.x, IPBENELHGHG.root.position.y, vector.z);
				}
			}
			return hitInfo;
		}

		private void CLPKGDCFEIH()
		{
			Quaternion b = GBLKHGDCMOI();
			JEOBKKJDPFE = Quaternion.Slerp(JEOBKKJDPFE, b, PHLIBECGKMO * IPBENELHGHG.footRotationSpeed);
		}

		public void KEINKKPOJNL()
		{
			if (JOHCLJKEGLP)
			{
				HOIOOMJHBJL = PPJGFEAOAKE.position;
				BILAIJGNGMJ = Time.deltaTime;
			}
		}

		private Vector3 AEMIOMDJBCA(Vector3 EDMLKCMJGCP)
		{
			if (IPBENELHGHG.quality == Quality.Best)
			{
				return EDMLKCMJGCP;
			}
			return Vector3.RotateTowards(PDOJHIHOJKC, EDMLKCMJGCP, IPBENELHGHG.maxFootRotationAngle * ((float)Math.PI / 180f), PHLIBECGKMO);
		}

		public void DJDHCBOKDCK()
		{
			if (!JOHCLJKEGLP || IPBENELHGHG.maxStep <= 0f)
			{
				return;
			}
			DPADODCKOMF = (LPIMDJODFJM ? EICOMMHLCJL : PPJGFEAOAKE.position);
			LPIMDJODFJM = false;
			PHLIBECGKMO = Time.time - BILAIJGNGMJ;
			BILAIJGNGMJ = Time.time;
			if (PHLIBECGKMO == 0f)
			{
				return;
			}
			PDOJHIHOJKC = IPBENELHGHG.up;
			JLMMALJOADH = float.PositiveInfinity;
			BIMLBBMNGDF = (DPADODCKOMF - HOIOOMJHBJL) / PHLIBECGKMO;
			HOIOOMJHBJL = DPADODCKOMF;
			Vector3 vector = BIMLBBMNGDF * IPBENELHGHG.prediction;
			if (IPBENELHGHG.footRadius <= 0f)
			{
				IPBENELHGHG.quality = Quality.Fastest;
			}
			PKBIBPOKJEJ = false;
			switch (IPBENELHGHG.quality)
			{
			case Quality.Fastest:
			{
				RaycastHit raycastHit = JEJGLPCEMHK(vector);
				BPKJEJIOELG(raycastHit.normal, raycastHit.point);
				if (raycastHit.collider != null)
				{
					PKBIBPOKJEJ = true;
				}
				break;
			}
			case Quality.Simple:
			{
				DEDBJHGPIKJ = JEJGLPCEMHK(Vector3.zero);
				Vector3 vector2 = IPBENELHGHG.FGCANNKCBCM();
				if (IIMOLGOHLBB)
				{
					vector2 = -vector2;
				}
				RaycastHit raycastHit2 = JEJGLPCEMHK(vector2 + vector);
				RaycastHit raycastHit3 = JEJGLPCEMHK(IPBENELHGHG.root.right * IPBENELHGHG.footRadius * 0.5f);
				if (DEDBJHGPIKJ.collider != null || raycastHit2.collider != null || raycastHit3.collider != null)
				{
					PKBIBPOKJEJ = true;
				}
				Vector3 vector3 = Vector3.Cross(raycastHit2.point - DEDBJHGPIKJ.point, raycastHit3.point - DEDBJHGPIKJ.point).normalized;
				if (Vector3.Dot(vector3, PDOJHIHOJKC) < 0f)
				{
					vector3 = -vector3;
				}
				DMCJBIAEILK(vector3, DEDBJHGPIKJ.point, DEDBJHGPIKJ.point);
				break;
			}
			case Quality.Best:
				DEDBJHGPIKJ = JEJGLPCEMHK(IIMOLGOHLBB ? (-IPBENELHGHG.FGCANNKCBCM()) : Vector3.zero);
				NCGDCGMLBBK = AEHNEJLNLPB(vector);
				if (DEDBJHGPIKJ.collider != null || NCGDCGMLBBK.collider != null)
				{
					PKBIBPOKJEJ = true;
				}
				DMCJBIAEILK(NCGDCGMLBBK.normal, NCGDCGMLBBK.point, DEDBJHGPIKJ.point);
				break;
			}
			float num = HOJCEDLCLAF;
			if (!IPBENELHGHG.rootGrounded)
			{
				num = 0f;
			}
			PMPPKDHLAPD = BCGPHILMBND.HLCCLMHONGE(PMPPKDHLAPD, num, IPBENELHGHG.footSpeed, IPBENELHGHG.footSpeed);
			PMPPKDHLAPD = Mathf.Lerp(PMPPKDHLAPD, num, PHLIBECGKMO * IPBENELHGHG.footSpeed);
			float num2 = IPBENELHGHG.MBNBHMPLEOG(DPADODCKOMF, IPBENELHGHG.root.position);
			float num3 = Mathf.Clamp(IPBENELHGHG.maxStep - num2, 0f, IPBENELHGHG.maxStep);
			PMPPKDHLAPD = Mathf.Clamp(PMPPKDHLAPD, 0f - num3, PMPPKDHLAPD);
			CLPKGDCFEIH();
			PICDOLGCDAO = DPADODCKOMF - PDOJHIHOJKC * PMPPKDHLAPD;
			float footRotationWeight = IPBENELHGHG.footRotationWeight;
			CFAMCHLGEMI = ((footRotationWeight >= 1f) ? JEOBKKJDPFE : Quaternion.Slerp(Quaternion.identity, JEOBKKJDPFE, footRotationWeight));
		}
	}

	public class NIEFBOEADEB
	{
		[CompilerGenerated]
		private Vector3 GOPOANGLPDA__BackingField;

		[CompilerGenerated]
		private float MNNCJEMADDE__BackingField;

		private Grounding IPBENELHGHG;

		private Vector3 FLPDPDLEMKL;

		private float FOHIPGKELJM;

		private bool JOHCLJKEGLP;

		private float BILAIJGNGMJ;

		public Vector3 PMPPKDHLAPD
		{
			[CompilerGenerated]
			get
			{
				return GOPOANGLPDA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GOPOANGLPDA__BackingField = value;
			}
		}

		public float LKGENLHAFCK
		{
			[CompilerGenerated]
			get
			{
				return MNNCJEMADDE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MNNCJEMADDE__BackingField = value;
			}
		}

		public void KEINKKPOJNL()
		{
			if (JOHCLJKEGLP)
			{
				FLPDPDLEMKL = IPBENELHGHG.root.transform.position;
				BILAIJGNGMJ = Time.time;
			}
		}

		public void DJDHCBOKDCK(float JJNIKPDPDHK, float LPDHHMNHEII, bool PKBIBPOKJEJ)
		{
			if (!JOHCLJKEGLP)
			{
				return;
			}
			float num = Time.time - BILAIJGNGMJ;
			BILAIJGNGMJ = Time.time;
			if (!(num <= 0f))
			{
				float b = JJNIKPDPDHK + LPDHHMNHEII;
				if (!IPBENELHGHG.rootGrounded)
				{
					b = 0f;
				}
				LKGENLHAFCK = Mathf.Lerp(LKGENLHAFCK, b, num * IPBENELHGHG.pelvisSpeed);
				Vector3 dHJCDCCAMOA = IPBENELHGHG.root.position - FLPDPDLEMKL;
				FLPDPDLEMKL = IPBENELHGHG.root.position;
				FOHIPGKELJM = BCGPHILMBND.HLCCLMHONGE(FOHIPGKELJM, PKBIBPOKJEJ ? 1f : 0f, 1f, 10f);
				LKGENLHAFCK -= IPBENELHGHG.MBNBHMPLEOG(dHJCDCCAMOA, Vector3.zero) * IPBENELHGHG.pelvisDamper * FOHIPGKELJM;
				PMPPKDHLAPD = IPBENELHGHG.up * LKGENLHAFCK;
			}
		}

		public NIEFBOEADEB()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		public void DIJEBFFMCGA(Grounding IPBENELHGHG)
		{
			this.IPBENELHGHG = IPBENELHGHG;
			JOHCLJKEGLP = true;
			KEINKKPOJNL();
		}

		public void GGMBBFPLMHH()
		{
			FLPDPDLEMKL = IPBENELHGHG.root.transform.position;
			BILAIJGNGMJ = Time.deltaTime;
			PMPPKDHLAPD = Vector3.zero;
			LKGENLHAFCK = 0f;
		}
	}

	[Tooltip("Layers to ground the character to. Make sure to exclude the layer of the character controller.")]
	public LayerMask layers;

	[Tooltip("Max step height. Maximum vertical distance of Grounding from the root of the character.")]
	public float maxStep = 0.5f;

	[Tooltip("The height offset of the root.")]
	public float heightOffset;

	[Tooltip("The speed of moving the feet up/down.")]
	public float footSpeed = 2.5f;

	[Tooltip("CapsuleCast radius. Should match approximately with the size of the feet.")]
	public float footRadius = 0.15f;

	[Tooltip("Offset of the foot center along character forward axis.")]
	[HideInInspector]
	public float footCenterOffset;

	[Tooltip("Amount of velocity based prediction of the foot positions.")]
	public float prediction = 0.05f;

	[Tooltip("Weight of rotating the feet to the ground normal offset.")]
	[Range(0f, 1f)]
	public float footRotationWeight = 1f;

	[Tooltip("Speed of slerping the feet to their grounded rotations.")]
	public float footRotationSpeed = 7f;

	[Tooltip("Max Foot Rotation Angle. Max angular offset from the foot's rotation.")]
	[Range(0f, 90f)]
	public float maxFootRotationAngle = 45f;

	[Tooltip("If true, solver will rotate with the character root so the character can be grounded for example to spherical planets. For performance reasons leave this off unless needed.")]
	public bool rotateSolver;

	[Tooltip("The speed of moving the character up/down.")]
	public float pelvisSpeed = 5f;

	[Tooltip("Used for smoothing out vertical pelvis movement (range 0 - 1).")]
	[Range(0f, 1f)]
	public float pelvisDamper;

	[Tooltip("The weight of lowering the pelvis to the lowest foot.")]
	public float lowerPelvisWeight = 1f;

	[Tooltip("The weight of lifting the pelvis to the highest foot. This is useful when you don't want the feet to go too high relative to the body when crouching.")]
	public float liftPelvisWeight;

	[Tooltip("The radius of the spherecast from the root that determines whether the character root is grounded.")]
	public float rootSphereCastRadius = 0.1f;

	[Tooltip("If false, keeps the foot that is over a ledge at the root level. If true, lowers the overstepping foot and body by the 'Max Step' value.")]
	public bool overstepFallsDown = true;

	[Tooltip("The raycasting quality. Fastest is a single raycast per foot, Simple is three raycasts, Best is one raycast and a capsule cast per foot.")]
	public Quality quality = Quality.Best;

	public bool isLegBox;

	public Vector3[] legBoxOffsets;

	public Vector3[] legBoxSizes;

	private bool initiated;

	public NILMCKJFJDD[] legs { get; private set; }

	public NIEFBOEADEB pelvis { get; private set; }

	public bool isGrounded { get; private set; }

	public Transform root { get; private set; }

	public RaycastHit rootHit { get; private set; }

	public bool rootGrounded => rootHit.distance < maxStep * 2f;

	public Vector3 up
	{
		get
		{
			if (!useRootRotation)
			{
				return Vector3.up;
			}
			return root.up;
		}
	}

	private bool useRootRotation
	{
		get
		{
			if (!rotateSolver)
			{
				return false;
			}
			if (root.up == Vector3.up)
			{
				return false;
			}
			return true;
		}
	}

	public void Update()
	{
		if (!initiated)
		{
			return;
		}
		if ((int)layers == 0)
		{
			HAJCHPBDPMN("Grounding layers are set to nothing. Please add a ground layer.");
		}
		maxStep = Mathf.Clamp(maxStep, 0f, maxStep);
		footRadius = Mathf.Clamp(footRadius, 0.0001f, maxStep);
		pelvisDamper = Mathf.Clamp(pelvisDamper, 0f, 1f);
		rootSphereCastRadius = Mathf.Clamp(rootSphereCastRadius, 0.0001f, rootSphereCastRadius);
		maxFootRotationAngle = Mathf.Clamp(maxFootRotationAngle, 0f, 90f);
		prediction = Mathf.Clamp(prediction, 0f, prediction);
		footSpeed = Mathf.Clamp(footSpeed, 0f, footSpeed);
		rootHit = GKNIKNECAPB();
		float num = float.NegativeInfinity;
		float num2 = float.PositiveInfinity;
		isGrounded = false;
		NILMCKJFJDD[] array = legs;
		foreach (NILMCKJFJDD nILMCKJFJDD in array)
		{
			nILMCKJFJDD.DJDHCBOKDCK();
			if (nILMCKJFJDD.PMPPKDHLAPD > num)
			{
				num = nILMCKJFJDD.PMPPKDHLAPD;
			}
			if (nILMCKJFJDD.PMPPKDHLAPD < num2)
			{
				num2 = nILMCKJFJDD.PMPPKDHLAPD;
			}
			if (nILMCKJFJDD.PKBIBPOKJEJ)
			{
				isGrounded = true;
			}
		}
		num = Mathf.Max(num, 0f);
		num2 = Mathf.Min(num2, 0f);
		pelvis.DJDHCBOKDCK((0f - num) * lowerPelvisWeight, (0f - num2) * liftPelvisWeight, isGrounded);
	}

	public bool AFFJPPPMDLD(ref string MMIMCGDGAMJ)
	{
		if (root == null)
		{
			MMIMCGDGAMJ = "Root transform is null. Can't initiate Grounding.";
			return false;
		}
		if (legs == null)
		{
			MMIMCGDGAMJ = "Grounding legs is null. Can't initiate Grounding.";
			return false;
		}
		if (pelvis == null)
		{
			MMIMCGDGAMJ = "Grounding pelvis is null. Can't initiate Grounding.";
			return false;
		}
		if (legs.Length == 0)
		{
			MMIMCGDGAMJ = "Grounding has 0 legs. Can't initiate Grounding.";
			return false;
		}
		return true;
	}

	public void DIJEBFFMCGA(Transform IIHMKDNGOAA, Transform[] LLOFEPDPCGP)
	{
		root = IIHMKDNGOAA;
		initiated = false;
		rootHit = default;
		if (legs == null)
		{
			legs = new NILMCKJFJDD[LLOFEPDPCGP.Length];
		}
		if (legs.Length != LLOFEPDPCGP.Length)
		{
			legs = new NILMCKJFJDD[LLOFEPDPCGP.Length];
		}
		for (int i = 0; i < LLOFEPDPCGP.Length; i++)
		{
			if (legs[i] == null)
			{
				legs[i] = new NILMCKJFJDD();
			}
		}
		if (pelvis == null)
		{
			pelvis = new NIEFBOEADEB();
		}
		string MMIMCGDGAMJ = string.Empty;
		if (!AFFJPPPMDLD(ref MMIMCGDGAMJ))
		{
			FBGGNGGLJNB.CMHFCBLMKEL(MMIMCGDGAMJ, IIHMKDNGOAA);
		}
		else if (Application.isPlaying)
		{
			for (int j = 0; j < LLOFEPDPCGP.Length; j++)
			{
				legs[j].DIJEBFFMCGA(this, LLOFEPDPCGP[j], j);
			}
			pelvis.DIJEBFFMCGA(this);
			initiated = true;
		}
	}

	public void HAJCHPBDPMN(string DKMPBDOFJNA)
	{
		FBGGNGGLJNB.CMHFCBLMKEL(DKMPBDOFJNA, root);
	}

	public RaycastHit GKNIKNECAPB(float CNGIEKAEBKD = 10f)
	{
		RaycastHit hitInfo = default;
		Vector3 vector = up;
		Vector3 zero = Vector3.zero;
		NILMCKJFJDD[] array = legs;
		foreach (NILMCKJFJDD nILMCKJFJDD in array)
		{
			zero += nILMCKJFJDD.PPJGFEAOAKE.position;
		}
		zero /= (float)legs.Length;
		hitInfo.point = zero - vector * maxStep * 10f;
		float num = CNGIEKAEBKD + 1f;
		hitInfo.distance = maxStep * num;
		if (maxStep <= 0f)
		{
			return hitInfo;
		}
		if (quality != Quality.Best)
		{
			Physics.Raycast(zero + vector * maxStep, -vector, out hitInfo, maxStep * num, layers, QueryTriggerInteraction.Ignore);
		}
		else
		{
			Physics.SphereCast(zero + vector * maxStep, rootSphereCastRadius, -up, out hitInfo, maxStep * num, layers, QueryTriggerInteraction.Ignore);
		}
		return hitInfo;
	}

	public Vector3 JNFHLFEBAHG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= legBoxOffsets.Length)
		{
			return Vector3.zero;
		}
		return legBoxOffsets[JFDBEBMJNEE];
	}

	public void GGMBBFPLMHH()
	{
		if (Application.isPlaying)
		{
			pelvis.GGMBBFPLMHH();
			NILMCKJFJDD[] array = legs;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GGMBBFPLMHH();
			}
		}
	}

	public Vector3 FGCANNKCBCM()
	{
		return root.forward * footRadius + root.forward * footCenterOffset;
	}

	public float MBNBHMPLEOG(Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE)
	{
		if (useRootRotation)
		{
			return (Quaternion.Inverse(root.rotation) * (DHJCDCCAMOA - MMDAOCFNNBE)).y;
		}
		return DHJCDCCAMOA.y - MMDAOCFNNBE.y;
	}

	public Vector3 JHPNAMCAJOM(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= legBoxSizes.Length)
		{
			return Vector3.zero;
		}
		return legBoxSizes[JFDBEBMJNEE];
	}

	public Vector3 BNFMOCDNEHC()
	{
		if (!initiated)
		{
			return Vector3.up;
		}
		Vector3 vector = up;
		Vector3 vector2 = vector;
		for (int i = 0; i < legs.Length; i++)
		{
			Vector3 vector3 = legs[i].PICDOLGCDAO - root.position;
			Vector3 normal = vector;
			Vector3 tangent = vector3;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			vector2 = Quaternion.FromToRotation(tangent, vector3) * vector2;
		}
		return vector2;
	}

	public Vector3 PFJADOLABPJ(Vector3 NECKPKCEBJM)
	{
		if (useRootRotation)
		{
			Vector3 tangent = NECKPKCEBJM;
			Vector3 normal = root.up;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			return Vector3.Project(NECKPKCEBJM, tangent);
		}
		NECKPKCEBJM.y = 0f;
		return NECKPKCEBJM;
	}
}
