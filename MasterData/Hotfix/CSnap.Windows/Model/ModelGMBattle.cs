using System.Collections.Generic;

namespace Model;

public class ModelGMBattle : ModelBase
{
	public List<int> buffList = new List<int>();

	public DamageRingBuffer<DamageGMRecord> HurtList = new DamageRingBuffer<DamageGMRecord>(10);

	public DamageRingBuffer<DamageGMRecord> BeHurtList = new DamageRingBuffer<DamageGMRecord>(10);

	protected override void OnReset()
	{
		buffList.Clear();
		HurtList.Clear();
		BeHurtList.Clear();
	}
}
