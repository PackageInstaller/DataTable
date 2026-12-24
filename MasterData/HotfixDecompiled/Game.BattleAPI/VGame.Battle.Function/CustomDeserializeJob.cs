namespace VGame.Battle.Function
{
	public class CustomDeserializeJob : DeserializeJobBase
	{
		public bool afterSerializeLogic;

		public string path;

		public Func<string, object> deserializeFunc;

		[PoolManualRelease("由 OnCompleted 统一归还 s_deserializeJobPool")]
		private static ObjectPool<CustomDeserializeJob> s_deserializeJobPool = new ObjectPool<CustomDeserializeJob>(null, (CustomDeserializeJob item) =>
		{
			item.path = string.Empty;
			item.deserializeFunc = null;
			item.afterSerializeLogic = (byte)(0) != 0;
		});

		public static CustomDeserializeJob GetFromPool()
		{
			return ((ObjectPool<CustomDeserializeJob>)(s_deserializeJobPool)).Get();
		}

		protected override void OnDeserialize()
		{
			IfsSerializationCallbackReceiver ifsSerializationCallbackReceiver = default;
			object obj = default;
						goto __obf_state_10_default;
			__obf_state_10_1:
				ifsSerializationCallbackReceiver = obj as IfsSerializationCallbackReceiver;
				if (ifsSerializationCallbackReceiver != null)
				{
					goto __obf_state_10_2;
				}
				return;
			__obf_state_10_default:
				if (deserializeFunc != null)
				{
					goto __obf_state_10_0;
				}
				return;
			__obf_state_10_0:
				obj = deserializeFunc(path);
				if (afterSerializeLogic)
				{
					goto __obf_state_10_1;
				}
				return;
			__obf_state_10_2:
				((IfsSerializationCallbackReceiver)(ifsSerializationCallbackReceiver)).OnAfterDeserialize();
				return;


		}

		protected override void OnCompleted()
		{
			((ObjectPool<CustomDeserializeJob>)(s_deserializeJobPool)).Release((CustomDeserializeJob)(this));
		}
	}
}
