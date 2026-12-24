namespace Slate
{
	public struct TransformRecorder
	{
		public RuntimeRecorder.RecorderProperty[] recordedProperties { get; private set; }

		public Transform transform { get; private set; }

		public string hierarchyPath { get; private set; }

		public System.Type type => typeof(Transform);

		public unsafe TransformRecorder(string hierarchyPath, Transform transform)
		{
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->hierarchyPath = (string)(hierarchyPath);
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform = (Transform)(transform);
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties = (new RuntimeRecorder.RecorderProperty[ExprUtility.Add((-201418147), (201418157))]);
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->InitProperties();
		}

		private unsafe void InitProperties()
		{
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[ExprUtility.Multiply((-1691519837), (0))] = new RuntimeRecorder.RecorderProperty("localPosition.x");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[1] = new RuntimeRecorder.RecorderProperty("localPosition.y");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[2] = new RuntimeRecorder.RecorderProperty("localPosition.z");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[3] = new RuntimeRecorder.RecorderProperty("localRotation.x");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[ExprUtility.Add((2018297415), (-2018297411))] = new RuntimeRecorder.RecorderProperty("localRotation.y");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[5] = new RuntimeRecorder.RecorderProperty("localRotation.z");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[6] = new RuntimeRecorder.RecorderProperty("localRotation.w");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[7] = new RuntimeRecorder.RecorderProperty("localScale.x");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[8] = new RuntimeRecorder.RecorderProperty("localScale.y");
			((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[9] = new RuntimeRecorder.RecorderProperty("localScale.z");
		}

		public unsafe void RecordFrame(float time)
		{
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[0])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localPosition.x));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[1])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localPosition.y));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[2])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localPosition.z));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[3])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localRotation.x));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[4])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localRotation.y));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[5])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localRotation.z));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[6])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localRotation.w));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[7])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localScale.x));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[8])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localScale.y));
			((RuntimeRecorder.RecorderProperty*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->recordedProperties[9])))->Record((time), (((Transform)(((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->transform)).localScale.z));
		}
	}
}
