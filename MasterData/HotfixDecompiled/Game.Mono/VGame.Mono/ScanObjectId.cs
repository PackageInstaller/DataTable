namespace VGame.Mono
{
	[DisallowMultipleComponent]
	public class ScanObjectId : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("识别物体id，需与 PhoneScanObjectNode 识物物体列表中的 物体id 一致")]
		private int objectId;

		private Collider _cachedCollider;

		private bool _colliderCached;

		public int ObjectId
		{
			get
			{
				return objectId;
			}
			set
			{
				objectId = value;
			}
		}

		public Collider CachedCollider
		{
			get
			{
								goto __obf_state_94_default;
				__obf_state_94_default:
					if (!_colliderCached)
					{
						goto __obf_state_94_2;
					}
					goto IL_0022;
				__obf_state_94_2:
					_cachedCollider = ((UnityEngine.Component)(this)).GetComponent<Collider>();
					_colliderCached = (byte)(1) != 0;
					goto IL_0022;
				__obf_state_94_0:
					{
						return _cachedCollider;
					}
				IL_0022:
					goto __obf_state_94_0;


			}
		}

		private void Reset()
		{
			((ScanObjectId)(this)).EnsureBoxCollider();
		}

		private void EnsureBoxCollider()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((UnityEngine.Component)(this)).GetComponent<Collider>()) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<BoxCollider>();
					return;
				}
				num = 1;
			}
		}
	}
}
