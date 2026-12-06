using System.ComponentModel;

public enum FICGMBKFCJI
{
	Invalied,
	[Description("施法者")]
	Releaser,
	[Description("承受者")]
	Receiver,
	[Description("父特效")]
	ParentEffect,
	[Description("选择点")]
	ChosePoint,
	[Description("任意点")]
	AnyPoint,
	[Description("相机点")]
	CameraPoint
}
