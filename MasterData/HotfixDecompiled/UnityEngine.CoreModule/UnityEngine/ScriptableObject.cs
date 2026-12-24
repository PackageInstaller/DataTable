namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[ExtensionOfNativeClass]
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
	[NativeClass(null)]
	public class ScriptableObject : Object
	{
		public ScriptableObject()
		{
			CreateScriptableObject(this);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[Obsolete("Use EditorUtility.SetDirty instead")]
		[NativeConditional("ENABLE_MONO")]
		public extern void SetDirty();

		public static ScriptableObject CreateInstance(string className)
		{
			return CreateScriptableObjectInstanceFromName(className);
		}

		public static ScriptableObject CreateInstance(Type type)
		{
			return CreateScriptableObjectInstanceFromType(type, applyDefaultsAndReset: true);
		}

		public static T CreateInstance<T>() where T : ScriptableObject
		{
			return (T)CreateInstance(typeof(T));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal static ScriptableObject CreateInstance(Type type, Action<ScriptableObject> initialize)
		{
			if (!typeof(ScriptableObject).IsAssignableFrom(type))
			{
				throw new ArgumentException("Type must inherit ScriptableObject.", "type");
			}
			ScriptableObject scriptableObject = CreateScriptableObjectInstanceFromType(type, applyDefaultsAndReset: false);
			try
			{
				initialize(scriptableObject);
			}
			finally
			{
				ResetAndApplyDefaultInstances(scriptableObject);
			}
			return scriptableObject;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(IsThreadSafe = true)]
		private static extern void CreateScriptableObject([Writable] ScriptableObject self);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("Scripting::CreateScriptableObject")]
		private static extern ScriptableObject CreateScriptableObjectInstanceFromName(string className);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "Scripting::CreateScriptableObjectWithType", IsFreeFunction = true, ThrowsException = true)]
		internal static extern ScriptableObject CreateScriptableObjectInstanceFromType(Type type, bool applyDefaultsAndReset);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("Scripting::ResetAndApplyDefaultInstances")]
		internal static extern void ResetAndApplyDefaultInstances([UnityEngine.Bindings.NotNull("NullExceptionObject")] Object obj);
	}
}
