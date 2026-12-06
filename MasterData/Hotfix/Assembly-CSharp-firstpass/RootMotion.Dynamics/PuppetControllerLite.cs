using System;
using UnityEngine;

namespace RootMotion.Dynamics;

public class PuppetControllerLite : MonoBehaviour, CHNEBJENGEA
{
	[Serializable]
	public class Group
	{
		public string name;

		[Tooltip("The muscle groups to apply this pinWeightMlp and muscleWeightMlp to.")]
		public int[] indices = new int[0];

		[Range(0f, 1f)]
		public float pinWeightMlp = 0.5f;

		[Range(0f, 1f)]
		public float muscleWeightMlp = 0.5f;

		[Tooltip("When the puppet is touched, sets muscle Rigidbody drag to this value to reduce the rubber chicken effect.")]
		public float drag = 2f;

		[Tooltip("The time of blending in this script's effects when the puppet is touched.")]
		public float blendInTime = 0.05f;

		[Tooltip("The time of blending out this script's effects when the puppet is not touched any more.")]
		public float blendOutTime = 1f;

		private float dam;

		private float damTime = -100f;

		private float damV;

		private float map;

		private float mapV;

		public bool enabled { get; private set; }

		public float mappingWeight { get; private set; }

		public void LOJPCDACCHN(Collision BMALJDGNHOM, CollisionEventBroadcaster BEHNOCIMPNN)
		{
			bool flag = false;
			for (int i = 0; i < indices.Length; i++)
			{
				if (BEHNOCIMPNN.muscle.index == indices[i])
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				damTime = Time.time;
				enabled = true;
			}
		}

		public void Update(PuppetMasterLite IODHGLEDMGI)
		{
			if (enabled)
			{
				bool flag = IODHGLEDMGI.pinWeight <= 0f;
				float num = ((Time.time > damTime + 0.2f) ? 0f : 1f);
				if (flag)
				{
					num = 1f;
				}
				float num2 = num;
				if (flag)
				{
					num2 = 1f;
				}
				dam = Mathf.SmoothDamp(smoothTime: (num > dam) ? blendInTime : blendOutTime, current: dam, target: num, currentVelocity: ref damV);
				if (num < dam && dam < 0.001f)
				{
					dam = 0f;
				}
				map = Mathf.SmoothDamp(smoothTime: (num2 > map) ? blendInTime : blendOutTime, current: map, target: num2, currentVelocity: ref mapV);
				if (num2 < map && map < 0.001f)
				{
					map = 0f;
				}
				if (flag)
				{
					dam = Mathf.Min(dam, map);
				}
				float num3 = (flag ? 0f : (drag * map));
				float angularDrag = (flag ? 0.05f : (drag * map));
				mappingWeight = Mathf.Lerp(0f, 1f, map);
				for (int i = 0; i < indices.Length; i++)
				{
					int num4 = indices[i];
					IODHGLEDMGI.muscles[num4].pinWeightMlp = Mathf.Lerp(1f, pinWeightMlp, dam);
					IODHGLEDMGI.muscles[num4].muscleWeightMlp = Mathf.Lerp(1f, muscleWeightMlp, dam);
					IODHGLEDMGI.muscles[num4].rigidbody.drag = num3;
					IODHGLEDMGI.muscles[num4].rigidbody.angularDrag = angularDrag;
				}
				if (dam <= 0f && map < 0f)
				{
					enabled = false;
				}
			}
		}
	}

	public PuppetMasterLite puppetMaster;

	public LayerMask collisionLayers;

	[Tooltip("When the puppet is touched, sets pin weight and muscle weight values for these groups.")]
	public Group[] groups = new Group[0];

	public void ILHCJBDFPDL(Collision BMALJDGNHOM, CollisionEventBroadcaster BEHNOCIMPNN)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (uint)/*Error near IL_0005: Stack underflow*/;
		/*Error near IL_0005: Read out of bounds.*/;
	}

	private void Start()
	{
		MuscleLite[] muscles = puppetMaster.muscles;
		foreach (MuscleLite muscleLite in muscles)
		{
			CollisionEventBroadcaster collisionEventBroadcaster = muscleLite.joint.gameObject.AddComponent<CollisionEventBroadcaster>();
			collisionEventBroadcaster.listener = this;
			collisionEventBroadcaster.muscle = muscleLite;
		}
	}

	private bool JFJKEGADLMB()
	{
		Group[] array = groups;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].enabled)
			{
				return true;
			}
		}
		return false;
	}

	public void LDBDEBDOGPF(Collision BMALJDGNHOM, CollisionEventBroadcaster BEHNOCIMPNN)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (uint)/*Error near IL_0005: Stack underflow*/;
		/*Error near IL_0005: Read out of bounds.*/;
	}

	private void FixedUpdate()
	{
		if (JFJKEGADLMB())
		{
			float num = 0f;
			Group[] array = groups;
			foreach (Group obj in array)
			{
				obj.Update(puppetMaster);
				num = Mathf.Max(num, obj.mappingWeight);
			}
			MuscleLite[] muscles = puppetMaster.muscles;
			for (int i = 0; i < muscles.Length; i++)
			{
				muscles[i].mappingWeightMlp = num;
			}
		}
	}

	private void GDBHNKDGADH(Collision BMALJDGNHOM, CollisionEventBroadcaster BEHNOCIMPNN)
	{
		if (!(BMALJDGNHOM.collider.transform.root == transform) && PEMJKOEHKGK.IFJABGMAMOB(collisionLayers, BMALJDGNHOM.collider.gameObject.layer))
		{
			Group[] array = groups;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].LOJPCDACCHN(BMALJDGNHOM, BEHNOCIMPNN);
			}
		}
	}

	public void CAJPKBHDLNG(Collision BMALJDGNHOM, CollisionEventBroadcaster BEHNOCIMPNN)
	{
	}
}
