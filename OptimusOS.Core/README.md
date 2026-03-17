# OptimusOS.Core

OptimusOS.Core is the simulation library behind the OptimusOS desktop shell. It contains the hardware models, boot flow, kernel orchestration, scheduler, virtual file system, and application definitions that the WPF project consumes.

## Contents

- Hardware models for CPU, RAM, and hard drive resources
- Kernel services for booting, shutdown, mode switching, and process management
- Process scheduling with process control blocks and queue-based execution
- Virtual file and file manager types for in-memory storage
- Application metadata and factory logic for the built-in app set

## Purpose

This project keeps the operating system simulation separate from the UI so the shell can bind to a stable domain model. The result is a core library that is easier to test, extend, and reuse across different front ends.