namespace Sirenix.OdinInspector
{
	public abstract class SerializedComponent : UnityEngine.Component, ISerializationCallbackReceiver, ISupportsPrefabSerialization
	{
		[SerializeField]
		[HideInInspector]
		private SerializationData serializationData;

		SerializationData ISupportsPrefabSerialization.SerializationData
		{
			get
			{
				return serializationData;
			}
			set
			{
				serializationData = value;
			}
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			if (!Sirenix.Utilities.UnityExtensions.SafeIsUnityNull(this))
			{
				UnitySerializationUtility.DeserializeUnityObject(this, ref serializationData);
				OnAfterDeserialize();
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			if (!Sirenix.Utilities.UnityExtensions.SafeIsUnityNull(this))
			{
				OnBeforeSerialize();
				UnitySerializationUtility.SerializeUnityObject(this, ref serializationData);
			}
		}

		protected virtual void OnAfterDeserialize()
		{
		}

		protected virtual void OnBeforeSerialize()
		{
		}
	}
}
