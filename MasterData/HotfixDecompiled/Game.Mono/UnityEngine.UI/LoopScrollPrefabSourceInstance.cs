namespace UnityEngine.UI
{
	[Serializable]
	public class LoopScrollPrefabSourceInstance : LoopScrollPrefabSource
	{
		public string prefabName;

		public int poolSize = 5;

		private bool inited;

		public virtual GameObject GetObject(int index)
		{
			try
			{
								goto __obf_state_29_default;
				__obf_state_29_default:
					if (!inited)
					{
						goto __obf_state_29_2;
					}
					goto IL_0081;
				__obf_state_29_2:
					GameObjectPoolHelper.InitPool((string)(prefabName), (poolSize), (PoolInflationType)(1), (PoolEvictPolicy)(ExprUtility.Multiply((-1691519837), (0))), (1625819369));
					inited = (byte)(1) != 0;
					goto IL_0081;
				__obf_state_29_0:
					{
						return GameObjectPoolHelper.GetObjectFromPool((string)(prefabName), (((byte)(1))) != 0, (0));
					}
				IL_0081:
					goto __obf_state_29_0;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.LogError((ex));
					return null;
				}
			}
		}

		public virtual void ReturnObject(Transform go, bool isDestroy = false)
		{
			try
			{
				switch (isDestroy ? 1 : 0)
				{
				case 0:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((UnityEngine.Component)(go)).gameObject), (((byte)(1))) != 0);
					break;
				default:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(go)).gameObject));
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				UnityEngine.Debug.LogError((ex));
			}
		}
	}
}
