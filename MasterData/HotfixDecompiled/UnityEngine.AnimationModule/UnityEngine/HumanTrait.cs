namespace UnityEngine
{
	[NativeHeader("Modules/Animation/HumanTrait.h")]
	public class HumanTrait
	{
		public static extern int MuscleCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public static extern string[] MuscleName
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("GetMuscleNames")]
			get;
		}

		public static extern int BoneCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public static extern string[] BoneName
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("MonoBoneNames")]
			get;
		}

		public static extern int RequiredBoneCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("RequiredBoneCount")]
			get;
		}

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern int GetBoneIndexFromMono(int humanId);

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern int GetBoneIndexToMono(int boneIndex);

		public static int MuscleFromBone(int i, int dofIndex)
		{
			return Internal_MuscleFromBone(GetBoneIndexFromMono(i), dofIndex);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("MuscleFromBone")]
		private static extern int Internal_MuscleFromBone(int i, int dofIndex);

		public static int BoneFromMuscle(int i)
		{
			return GetBoneIndexToMono(Internal_BoneFromMuscle(i));
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("BoneFromMuscle")]
		private static extern int Internal_BoneFromMuscle(int i);

		public static bool RequiredBone(int i)
		{
			return Internal_RequiredBone(GetBoneIndexFromMono(i));
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("RequiredBone")]
		private static extern bool Internal_RequiredBone(int i);

		[MethodImpl((MethodImplOptions)4096)]
		public static extern float GetMuscleDefaultMin(int i);

		[MethodImpl((MethodImplOptions)4096)]
		public static extern float GetMuscleDefaultMax(int i);

		public static float GetBoneDefaultHierarchyMass(int i)
		{
			return Internal_GetBoneHierarchyMass(GetBoneIndexFromMono(i));
		}

		public static int GetParentBone(int i)
		{
			int num = Internal_GetParent(GetBoneIndexFromMono(i));
			return (num != -1) ? GetBoneIndexToMono(num) : (-1);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetBoneHierarchyMass")]
		private static extern float Internal_GetBoneHierarchyMass(int i);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetParent")]
		private static extern int Internal_GetParent(int i);
	}
}
