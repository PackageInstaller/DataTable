-- trigger custom script

function activate_extra_button(char)
	self:ActivateExtraButton()
end

function attack_base(char)
	self:AttackBaseEnterTrigger(char)
end

function decrease_round(char)
	self:DeceaseRoundAtTrigger(char)
end

function start_timer(char)
	self:StartTimerAtTrigger(char, 10)
end