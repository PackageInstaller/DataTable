using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class DropReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DropReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9kcm9wLnByb3RvEghwcm90b19kYiKKAQoIVXNlckRyb3ASRAoRZHJv" + "cElkMlVuSGl0Q291bnQYASADKAsyKS5wcm90b19kYi5Vc2VyRHJvcC5Ecm9w" + "SWQyVW5IaXRDb3VudEVudHJ5GjgKFkRyb3BJZDJVbkhpdENvdW50RW50cnkS" + "CwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4AUITWhFweC9wcm90by9w" + "cm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserDrop), UserDrop.Parser, new string[1] { "DropId2UnHitCount" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
