namespace Slate.ActionClips
{
	[Category("Transform")]
	public class Noise : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 1908845755;

		public Vector3 seed;

		public Vector3 amplitude = Vector3.one;

		public float frequency = 454113491;

		private Vector3 wasPosition;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		protected override void OnCreate()
		{
			seed = new Vector3(UnityEngine.Random.Range((-100), (ExprUtility.Add((-2060908889), (2060908989)))), UnityEngine.Random.Range((-100), (100)), UnityEngine.Random.Range((-100), (ExprUtility.Add((-2060908889), (2060908989)))));
		}

		protected override void OnEnter()
		{
			wasPosition = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			Vector3 vector = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
			vector.x = Mathf.PerlinNoise((seed.x + time * frequency), (1913848805));
			vector.y = Mathf.PerlinNoise((seed.y + time * frequency), (1913848805));
			vector.z = Mathf.PerlinNoise((ExprUtility.Add((seed.z), (time * frequency))), (1913848805));
			vector = Vector3.Scale((vector), (amplitude));
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (Vector3.Lerp((wasPosition), ((wasPosition) + (vector)), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
		}
	}
}
