// Tipos de las respuestas de la API (JSON camelCase de ASP.NET Core).

export type Role = 'SuperAdmin' | 'AcademyAdmin' | 'Staff' | 'Student' | 'Guardian';

export interface PublicAcademy {
  id: string;
  tenantId: string;
  name: string;
  city?: string | null;
  sport?: string | null;
}

export interface LoginResponse {
  token: string;
  userId: string;
  email: string;
  fullName: string;
  /** Foto del usuario del personal (servidor 1.0.26+). */
  avatarUrl?: string | null;
  role: Role;
  academyId?: string | null;
  academyName?: string | null;
  requirePasswordChange: boolean;
  categoryId?: string | null;
  permissions: string[];
  isOwner?: boolean;
  academyWide?: boolean;
}

export interface Profile {
  firstName: string;
  lastName: string;
  email: string;
  phone?: string | null;
  role: Role;
  isOwner: boolean;
  fullAccess: boolean;
  roles: string[];
  headquarters: string[];
  categories: string[];
  permissionGroups: { name: string; items: string[] }[];
  recentLogins: { at: string; device: string }[];
}

export interface StudentSummary {
  id: string;
  firstName: string;
  lastName: string;
  documentNumber?: string | null;
  phone?: string | null;
  email?: string | null;
  age: number;
  dateOfBirth?: string | null;
  headquarterId: string;
  headquarterName: string;
  categoryId: string;
  categoryName: string;
  guardianId?: string | null;
  guardianName: string;
  guardianFirstName?: string;
  guardianLastName?: string;
  guardianPhone: string;
  guardianEmail?: string;
  isActive: boolean;
  enrollmentDate?: string;
  paymentStartDate?: string | null;
  withdrawalDate?: string | null;
  preferentialFee?: number | null;
  billingPlan?: BillingPlan;
  preferentialSessionFee?: number | null;
  isGuest?: boolean;
  isScholarship?: boolean;
  scholarshipPercentage?: number | null;
  /** Foto del alumno (ruta relativa a la API). Servidor 1.0.24+. */
  photoUrl?: string | null;
}

export interface Headquarter { id: string; name: string; address?: string | null; isActive: boolean }

export interface Category {
  id: string;
  headquarterId: string;
  headquarterName: string;
  name: string;
  startDateOfBirth: string;
  endDateOfBirth: string;
  monthlyFee: number;
  isActive: boolean;
  /** Libre: no se agrupa por edad (servidor 2026-11 en adelante). */
  isFree?: boolean;
  minAge?: number | null;
  /** Precio por sesión y paquete mensual (servidor 2026-11 en adelante). */
  sessionFee?: number;
  packageSessions?: number | null;
  packagePrice?: number | null;
}

export type BillingPlan = 'Monthly' | 'PerSession' | 'Package';

/** Acumulado del mes de un alumno por sesión o paquete. */
export interface SessionSummary {
  studentId: string; studentName: string; plan: BillingPlan; year: number; month: number;
  attended: number; sessionFee: number; cap: number; packageSessions?: number | null; packagePrice?: number | null;
  accrued: number; paidInField: number; capReached: boolean;
  /** Sesiones pagadas a las que faltó: se usan en la próxima sesión o liquidación. */
  creditAvailable?: number;
}

export interface GeneratedCredential { role: string; fullName: string; login: string; temporaryPassword: string }

export interface Debt {
  id: string;
  studentId: string;
  studentName: string;
  description: string;
  amount: number;
  amountPaid: number;
  amountPending: number;
  dueDate: string;
  isPaid: boolean;
  status: 'Pagado' | 'Vencido' | 'En Curso';
  daysOverdue: number;
  discountAmount?: number;
  discountDetail?: string | null;
  /** 1 mensualidad, 2 producto, 5 mora… */
  type?: number;
  /** Mensualidad vencida sin regularizar: la familia debe acercarse a administración. */
  requiresRegularization?: boolean;
  regularizedAt?: string | null;
  regularizedByName?: string | null;
  regularizationNote?: string | null;
  lateFeeAmount?: number | null;
  /** Concepto para filtrar (Mensualidad, Paquete, Sesiones, Arbitraje…). Versiones anteriores del servidor no lo envían. */
  concept?: string;
  installments: { id: string; amountPaid: number; paidAt: string; method: string; receiptNumber?: string | null }[];
}

export type ProofStatus = 'Pending' | 'Approved' | 'Rejected';

export interface PaymentProof {
  id: string;
  paymentRecordId: string;
  debtDescription: string;
  debtPending: number;
  /** Pagado después del vencimiento y sin regularizar: al aprobar se decide la mora. */
  requiresRegularization?: boolean;
  debtDueDate?: string;
  studentId: string;
  studentName: string;
  submittedByName: string;
  amount: number;
  method: string;
  operationNumber?: string | null;
  voucherUrl: string;
  paidOn: string;
  notes?: string | null;
  status: ProofStatus;
  createdAt: string;
  rejectionReason?: string | null;
  receiptNumber?: string | null;
}

export interface AttendanceMonth {
  month: string;
  yearMonth: string;
  present: number;
  justified: number;
  absent: number;
  total: number;
  records: { attendanceId: string; date: string; status: string; category?: string | null; notes?: string | null }[];
}

export interface MobileEvent {
  id: string;
  title: string;
  date: string; // YYYY-MM-DD
  startTime?: string | null; // HH:mm
  endTime?: string | null;
  type: 'Training' | 'Tournament' | 'Birthday' | 'Other';
  location?: string | null;
  category?: string | null;
  description?: string | null;
  allDay?: boolean;
  // Partidos (servidor desde 1.0.19)
  callTime?: string | null; // HH:mm de citación
  opponent?: string | null;
  round?: string | null;
  tournament?: string | null;
  matchStatus?: number | null; // 1 Programado, 2 Jugado, 3 Postergado, 4 Suspendido, 5/6 W.O.
  goalsFor?: number | null; // servidor desde 1.0.21
  goalsAgainst?: number | null;
}

export interface MyCall {
  callId: string;
  eventId: string;
  title: string;
  opponent?: string | null;
  startTime: string;
  endTime: string;
  location?: string | null;
  studentId: string;
  studentName: string;
  isConfirmed: boolean | null;
  callTime?: string | null; // ISO, hora de pared
  round?: string | null;
  tournamentName?: string | null;
  teamName?: string | null;
  matchStatus?: number | null;
}

/** Torneo del alumno (servidor desde 1.0.20). */
export interface MyTournament {
  tournamentId: string;
  name: string;
  organizer: string;
  status: number; // 1 Inscripción, 2 En curso, 3 Finalizado
  studentId: string;
  studentName: string;
  teamName: string;
  shirtNumber?: number | null;
  requiresAuthorization: boolean;
  authorizationText?: string | null;
  authorized: boolean;
  authorizedAt?: string | null;
  missingDocuments: string[];
  suspendedFor?: string | null;
  record: { played: number; won: number; drawn: number; lost: number; goalsFor: number; goalsAgainst: number; points: number };
  nextMatch?: string | null;
  lastResults: { date: string; round?: string | null; opponent?: string | null; goalsFor: number; goalsAgainst: number }[];
  /** Encuentros a los que fue convocado (servidor desde 1.0.21). */
  encounters?: MyEncounter[];
  /** Cobros del torneo que no son de un encuentro: inscripción, camiseta… (servidor 1.0.28+). */
  tournamentChargeLines?: string[];
}

export interface MyEncounter {
  eventId: string;
  startTime: string; // ISO hora de pared
  timePending: boolean;
  round?: string | null;
  opponent?: string | null;
  category?: string | null;
  location?: string | null;
  matchStatus: number;
  goalsFor?: number | null;
  goalsAgainst?: number | null;
  attendance?: 'present' | 'late' | 'absent' | 'excused' | null;
  charged: number;
  chargeLines: string[];
}

export interface Evaluation {
  id: string;
  period: string;
  evaluationDate: string;
  technical: number;
  tactical: number;
  physical: number;
  attitude: number;
  average: number;
  strengths?: string | null;
  toImprove?: string | null;
  goals?: string | null;
  comments?: string | null;
  isVisibleToFamily: boolean;
  evaluatorName: string;
}

export interface SportsSummary {
  matches: number;
  starts: number;
  minutes: number;
  goals: number;
  assists: number;
  yellowCards: number;
  redCards: number;
  averageRating?: number | null;
  recentMatches: { eventId: string; date: string; title: string; opponent?: string | null; score?: string | null; minutes: number; goals: number; assists: number; rating?: number | null }[];
}

/** Compañero de categoría que cumple hoy (servidor 1.0.27+). Solo el nombre. */
export interface BirthdayToday { studentId: string; name: string; isSelf: boolean; photoUrl?: string | null }

export interface Announcement {
  id: string;
  title: string;
  content: string;
  isPinned: boolean;
  datePosted: string;
  authorName: string;
}

export interface TrainingSession {
  eventId: string;
  title: string;
  date: string; // YYYY-MM-DD
  startTime: string; // HH:mm
  categoryId: string;
  categoryName: string;
  headquarterName: string;
  attendanceClosed: boolean;
  presentCount: number;
  absentCount: number;
  justifiedCount: number;
  totalStudents: number;
  attendanceTaken: boolean;
  /** Desde cuándo y hasta cuándo se puede marcar, en hora de pared. Sin markUntil no hay vencimiento (administrador). */
  markFrom?: string | null;
  markUntil?: string | null;
}

/** AttendanceStatus del backend: 1 Presente, 2 Ausente, 3 Tarde, 4 Justificado. */
export type AttendanceCode = 1 | 2 | 3 | 4;

export interface RosterStudent {
  studentId: string;
  firstName: string;
  lastName: string;
  /** Foto del alumno (servidor 1.0.24+). */
  avatarUrl?: string | null;
  attendanceId?: string | null;
  status?: AttendanceCode | null;
  notes?: string | null;
  markedVia?: 'QR' | 'Lista' | 'Automático' | null;
  markedByName?: string | null;
  markedAt?: string | null;
  billingPlan?: BillingPlan;
  /** Por sesión: precio estimado de la sesión y si ya se cargó / pagó (servidor 1.0.18+). */
  sessionFee?: number | null;
  /** False en partidos: no se cobran como sesión. */
  sessionBillable?: boolean;
  sessionCharged?: boolean;
  sessionPaid?: boolean;
}

export interface AbsenceStreak { studentId: string; name: string; category: string; absences: number; absentSince: string; contactPhone?: string | null }

export interface StaffSession {
  eventId: string; title: string; date: string; startTime: string; categoryName: string; headquarterName: string;
  staffId?: string | null; staffName?: string | null; staffAvatarUrl?: string | null; status?: AttendanceCode | null;
  substituteStaffId?: string | null; substituteName?: string | null;
  markedByName?: string | null; markedAt?: string | null; blockedReason?: string | null;
}
export interface StaffOption { id: string; name: string }
export interface StaffDay { sessions: StaffSession[]; trainers: StaffOption[] }

export interface FamilyNotice { id: string; studentId: string; title: string; body: string; createdAt: string; isRead: boolean }

export interface MedicalRecord {
  allergies?: string | null;
  medicalConditions?: string | null;
  emergencyContactName?: string | null;
  emergencyContactPhone?: string | null;
  weightKg?: number | null;
  heightCm?: number | null;
  bmi?: number | null;
  nutritionPlan?: string | null;
  nextNutritionConsultation?: string | null;
}

/** Cobros y gastos de un encuentro de torneo (servidor 1.0.28+, permiso de ver cobranzas). */
export interface EncounterFinance {
  eventId: string;
  players: number;
  notCharged: number;
  charged: number;
  collected: number;
  pending: number;
  expenses: number;
  result: number;
  lines: { feeName: string; count: number; charged: number; collected: number }[];
  /** status 1 = se cobra (asistió); los demás no se cobran (faltó, exonerado…). paymentRecordId: deuda en Cobranzas (servidores anteriores no lo envían). */
  charges?: { id: string; studentId: string; studentName: string; feeName: string; status: number; amount: number; amountPaid: number; isPaid: boolean; paymentRecordId?: string | null }[];
  expenseItems?: { id: string; description: string; amount: number }[];
}

export interface MatchResult {
  eventId: string;
  title: string;
  opponent?: string | null;
  startTime: string;
  goalsFor?: number | null;
  goalsAgainst?: number | null;
  matchNotes?: string | null;
  /** Ya hay estadísticas guardadas; si es false, "played" se propone según la lista de asistencia. */
  resultSaved?: boolean;
  /** La lista de asistencia del partido ya tiene marcas. */
  attendanceTaken?: boolean;
  players: {
    studentId: string; studentName: string; category: string; called: boolean; played: boolean; isStarter: boolean;
    /** Marca de la lista: 1 Presente, 2 Falta, 3 Tarde, 4 Justificado; null = sin marcar. */
    attendanceStatus?: AttendanceCode | null;
    minutes: number; goals: number; assists: number; yellowCards: number; redCards: number; rating?: number | null; notes?: string | null;
  }[];
}

export interface StaffPayment {
  id: string;
  periodMonth: number;
  periodYear: number;
  baseAmount: number;
  bonuses: number;
  deductions: number;
  totalPaid: number;
  status: number; // 0 pendiente, 1 pagado
  paidAt?: string | null;
  notes?: string | null;
}

/** Planilla del colaborador (GET /payroll/me). */
export interface PayrollSessionLine { eventId: string; title: string; time: string; hours: number; role: string; late: boolean; amount: number; rate: string }
export interface PayrollDay { date: string; hours: number; sessions: number; amount: number; items: PayrollSessionLine[] }
export interface PayrollCalc {
  staffId: string; staffName: string; scheme: string; frequency: string; periodStart: string; periodEnd: string; rateLabel: string;
  baseAmount: number; unitsAmount: number; hours: number; sessions: number; days: PayrollDay[];
  pendingAdvances: { id: string; date: string; concept: string; amount: number }[]; warnings: string[];
}
export interface PayrollPayment {
  id: string; periodStart: string; periodEnd: string; frequency: string; status: 'Draft' | 'Approved' | 'Paid';
  baseAmount: number; unitsAmount: number; hours?: number | null; sessions?: number | null; bonuses: number; deductions: number; total: number;
  lines: { id: string; kind: 'Bonus' | 'Deduction' | 'Advance'; concept: string; amount: number }[]; paidAt?: string | null;
}
export interface MyPayroll {
  scheme: string; frequency: string; current: PayrollCalc | null; payments: PayrollPayment[];
  pendingAdvances: { id: string; date: string; concept: string; amount: number }[];
}

export interface Dashboard {
  students: { active: number; newThisMonth: number; withdrawnThisMonth: number; byCategory: { categoryId: string; category: string; headquarter: string; count: number }[] };
  finance?: {
    billed: number; collected: number; pending: number; collectionRate: number; overdueAmount: number; overdueStudents: number;
    topOverdue: { studentId: string; name: string; category: string; amount: number; maxDaysOverdue: number }[];
  } | null;
  attendance: { rateLast30Days?: number | null; recordsLast30Days: number; lowAttendance: { studentId: string; name: string; category: string; rate: number }[]; absenceStreaks?: AbsenceStreak[] };
  upcomingEvents: { id: string; title: string; type: number; startTime: string; categories?: string | null; opponent?: string | null }[];
  birthdays: { studentId: string; name: string; category: string; date: string; turnsAge: number; isToday: boolean }[];
  alerts: { level: 'danger' | 'warning' | 'info'; message: string }[];
}

export interface Product { id: string; name: string; price: number; stock: number; isActive: boolean; productCategory?: string }

/** Cuenta familiar: apoderado, hermanos y todo lo pendiente (GET /receipts/family/{studentId}). */
export interface FamilyAccount {
  guardianId?: string | null;
  payerName: string;
  payerDocument?: string | null;
  payerPhone?: string | null;
  students: { studentId: string; name: string; categoryName: string; isActive: boolean }[];
  pendingDebts: Debt[];
  totalPending: number;
}

export interface Receipt {
  id?: string | null;
  number: string;
  issuedAt: string;
  payerName: string;
  method: string;
  operationNumber?: string | null;
  notes?: string | null;
  subtotal: number;
  discountTotal: number;
  total: number;
  status: 'Issued' | 'Voided';
  isPreview?: boolean;
  cashHandoverId?: string | null;
  /** Reparto del pago (solo en recibos mixtos). */
  payments?: { method: string; amount: number; operationNumber?: string | null }[];
  lines: {
    type: 'Debt' | 'Product'; description: string; studentId?: string | null; studentName?: string | null; quantity: number;
    unitPrice: number; discount: number; discountLabel?: string | null; total: number; paymentRecordId?: string | null; productId?: string | null;
  }[];
}

export interface DiscountRule {
  id: string; name: string; kind: 'Sibling' | 'EarlyPayment' | 'Promotion'; valueType: 'Percent' | 'Amount'; value: number;
  scope: 'MonthlyFees' | 'Products' | 'All'; isActive: boolean; isCurrentlyValid: boolean; label: string; categoryName?: string | null;
}

export interface CashHandover {
  id: string; collectorName: string; declaredAt: string; receiptsCount: number; expectedCash: number; digitalTotal: number;
  declaredCash: number; declaredDifference: number; notes?: string | null; status: 'Pending' | 'Received';
  receivedByName?: string | null; receivedAt?: string | null; receivedCash?: number | null; receivedDifference?: number | null; receivedNotes?: string | null;
}

export interface MyCash {
  collectorName: string; pendingReceipts: number; pendingCash: number; pendingDigital: number;
  byMethod: { method: string; count: number; total: number }[];
  receipts: Receipt[];
  recentHandovers: CashHandover[];
}
