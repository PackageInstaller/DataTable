public abstract class SafeSerializedMonoBehaviour : MonoBehaviour, ISerializationCallbackReceiver, ISupportsPrefabSerialization
{
	[SerializeField]
	[HideInInspector]
	private SerializationData serializationData;

	SerializationData ISupportsPrefabSerialization.SerializationData
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(200))
			{
				return WrappersManagerImpl.GetPatch(200).__Gen_Wrap_38(this);
			}
			return serializationData;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(201))
			{
				WrappersManagerImpl.GetPatch(201).__Gen_Wrap_39(this, value);
			}
			else
			{
				serializationData = value;
			}
		}
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		if (WrappersManagerImpl.IsPatched(202))
		{
			WrappersManagerImpl.GetPatch(202).__Gen_Wrap_11(this);
		}
		else if ((bool)this)
		{
			UnitySerializationUtility.DeserializeUnityObject(this, ref serializationData);
		}
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		if (WrappersManagerImpl.IsPatched(203))
		{
			WrappersManagerImpl.GetPatch(203).__Gen_Wrap_11(this);
		}
		else if ((bool)this)
		{
			UnitySerializationUtility.SerializeUnityObject(this, ref serializationData);
		}
	}
}
