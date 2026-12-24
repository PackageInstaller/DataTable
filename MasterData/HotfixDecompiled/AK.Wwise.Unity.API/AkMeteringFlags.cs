public enum AkMeteringFlags : byte
{
	AK_NoMetering = 0,
	AK_EnableBusMeter_Peak = 1,
	AK_EnableBusMeter_TruePeak = 2,
	AK_EnableBusMeter_RMS = 4,
	AK_EnableBusMeter_KPower = 0x10,
	AK_EnableBusMeter_3DMeter = 0x20
}
