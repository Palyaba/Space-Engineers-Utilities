        // Create function for PID control
        double getPIDSignal(
            double setpoint, 
            double currentValue, 
            double kP,
            PIDState state,
            double kI=0, 
            double kD=0, 
            double cumulativeError=0, 
            double lastError=0, 
            double integralGate=100
            )
        {
            // Current error
            double currentError = setpoint - currentValue;

            // Proportional term
            double signalP = currentError * kP;

            // For integral and derivative control, get the time difference
            double dt = Runtime.TimeSinceLastRun.TotalSeconds;

            // Integral term
            double signalI = 0;
            // Add the current error*dt to the cumulative value
            state.cumulativeError += currentError * dt;
            state.cumulativeError = MathHelper.Clamp(state.cumulativeError, -integralGate, integralGate);
            signalI = kI * cumulativeError;

            // Derivative term
            double signalD = 0;
            double errorRate = (lastError - currentError)/dt;
            signalD = kD * errorRate;
            // Update the state's lastError
            state.lastError = currentError;

            // Output the PID signal
            double totalSignal = signalP + signalI + signalD;
            return totalSignal;
        }
        
        // State to store cumulative and past errors for PID controller
        class PIDState
        {
            public double lastError = 0;
            public double cumulativeError = 0;
        }